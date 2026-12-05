using System.Collections.Concurrent;
using UptimeKumaRemoteServices.Repository;
using UptimeKumaRemoteServices.UnitOfWork;
using CronExpression = Cronos.CronExpression;

namespace UptimeKumaRemoteServices.Services;

// Polls enabled schedules on a fixed cadence and executes each attached monitor once its
// schedule's IntervalSeconds has elapsed. Last-run timestamps live only in memory (lost on
// restart), matching the rest of the app's in-memory persistence story.
public class MonitorSchedulerBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MonitorSchedulerBackgroundService> _logger;
    private readonly TimeSpan _pollingInterval;
    private readonly ConcurrentDictionary<int, DateTimeOffset> _lastRunAt = new();

    public MonitorSchedulerBackgroundService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<MonitorSchedulerBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;

        var pollingIntervalSeconds = configuration.GetValue("MonitorScheduler:PollingIntervalSeconds", 1);
        _pollingInterval = TimeSpan.FromSeconds(Math.Max(1, pollingIntervalSeconds));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PollOnceAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                // Catch-all so one bad poll can't crash the whole background service.
                _logger.LogError(ex, "Monitor scheduler poll failed.");
            }

            try
            {
                await Task.Delay(_pollingInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task PollOnceAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var scheduleUnitOfWork = scope.ServiceProvider.GetRequiredService<ScheduleUnitOfWork>();
        var monitorUnitOfWork = scope.ServiceProvider.GetRequiredService<MonitorUnitOfWork>();

        var now = DateTimeOffset.UtcNow;
        var dueSchedules = new List<ScheduleDefinition>();

        foreach (var schedule in await scheduleUnitOfWork.GetSchedulesAsync(monitorId: null, enabled: true))
        {
            var hasLastRun = _lastRunAt.TryGetValue(schedule.Id, out var lastRunValue);
            DateTimeOffset? lastRun = hasLastRun ? lastRunValue : null;

            if (!IsDue(schedule, now, lastRun))
            {
                continue;
            }

            // Mark as run now, before executing, so a slow run (or a run skipped below for being
            // outside the allowed window) doesn't get re-triggered — or burst-fire a backlog — on the next tick.
            _lastRunAt[schedule.Id] = now;

            if (!IsWithinAllowedWindow(schedule, now))
            {
                _logger.LogDebug("Schedule {ScheduleId} is due but outside its allowed window; skipping this occurrence.", schedule.Id);
                continue;
            }

            dueSchedules.Add(schedule);
        }

        foreach (var schedule in dueSchedules)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var monitors = await scheduleUnitOfWork.GetScheduleMonitorsAsync(schedule.Id) ?? [];
            foreach (var monitor in monitors)
            {
                try
                {
                    await monitorUnitOfWork.ExecuteMonitorCommandAsync(monitor.Id);
                }
                catch (Exception ex)
                {
                    // One monitor failing to execute shouldn't stop the rest of the schedule or the next poll.
                    _logger.LogWarning(ex, "Failed to execute monitor {MonitorId} ({MonitorName}) for schedule {ScheduleId}.", monitor.Id, monitor.Name, schedule.Id);
                }
            }
        }
    }

    private bool IsDue(ScheduleDefinition schedule, DateTimeOffset now, DateTimeOffset? lastRun)
    {
        return schedule.ScheduleType switch
        {
            "interval" => lastRun is null || now - lastRun.Value >= TimeSpan.FromSeconds(schedule.IntervalSeconds!.Value),
            "cron" => IsCronDue(schedule.CronExpression!, now, lastRun),
            _ => false // unknown type; ScheduleUnitOfWork validates on write, so this shouldn't happen
        };
    }

    // Looks for a cron occurrence in (lastRun, now]. On the first poll after startup (no lastRun yet),
    // only looks back one polling interval, rather than firing every historical occurrence at once.
    private bool IsCronDue(string cronExpressionText, DateTimeOffset now, DateTimeOffset? lastRun)
    {
        var cron = CronExpression.Parse(cronExpressionText);
        var from = (lastRun ?? now - _pollingInterval).UtcDateTime;
        var next = cron.GetNextOccurrence(from, inclusive: false);
        return next is not null && next.Value <= now.UtcDateTime;
    }

    // Applies the optional allowed-day/allowed-time-of-day constraint on top of whatever trigger fired the schedule.
    private static bool IsWithinAllowedWindow(ScheduleDefinition schedule, DateTimeOffset now)
    {
        if (schedule.AllowedDaysOfWeek is { Count: > 0 } days && !days.Contains(now.DayOfWeek))
        {
            return false;
        }

        if (schedule.AllowedTimeStart is { } start && schedule.AllowedTimeEnd is { } end)
        {
            var timeOfDay = TimeOnly.FromDateTime(now.UtcDateTime);
            var withinRange = start <= end
                ? timeOfDay >= start && timeOfDay < end
                : timeOfDay >= start || timeOfDay < end; // overnight window wraps past midnight
            if (!withinRange)
            {
                return false;
            }
        }

        return true;
    }
}
