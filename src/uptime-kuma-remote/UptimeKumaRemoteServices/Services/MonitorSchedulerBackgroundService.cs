using System.Collections.Concurrent;
using UptimeKumaRemoteServices.Messaging;
using UptimeKumaRemoteServices.Repository;
using UptimeKumaRemoteServices.UnitOfWork;
using CronExpression = Cronos.CronExpression;

namespace UptimeKumaRemoteServices.Services;

// Polls enabled schedules on a fixed cadence and executes each attached monitor once its
// schedule's IntervalSeconds has elapsed. Last-run timestamps live only in memory (lost on
// restart), matching the rest of the app's in-memory persistence story.
//
// Also listens for "schedule changed" messages over RabbitMQ (published by ScheduleUnitOfWork)
// to re-sync immediately instead of waiting out the rest of the polling interval. The listener is
// a latency optimization only: polling alone already re-reads every schedule from the database on
// every tick, so a missed or delayed message is harmless.
public class MonitorSchedulerBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly RabbitMqListener<ScheduleChangeMessage> _changeListener;
    private readonly ILogger<MonitorSchedulerBackgroundService> _logger;
    private readonly TimeSpan _pollingInterval;
    private readonly ConcurrentDictionary<int, DateTimeOffset> _lastRunAt = new();
    private readonly SemaphoreSlim _wakeSignal = new(0, 1);

    public MonitorSchedulerBackgroundService(
        IServiceScopeFactory scopeFactory,
        RabbitMqListener<ScheduleChangeMessage> changeListener,
        IConfiguration configuration,
        ILogger<MonitorSchedulerBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _changeListener = changeListener;
        _logger = logger;

        var pollingIntervalSeconds = configuration.GetValue("MonitorScheduler:PollingIntervalSeconds", 1);
        _pollingInterval = TimeSpan.FromSeconds(Math.Max(1, pollingIntervalSeconds));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _changeListener.MessageReceived += OnScheduleChanged;
        await _changeListener.StartAsync(stoppingToken);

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
                var delay = Task.Delay(_pollingInterval, stoppingToken);
                var wake = _wakeSignal.WaitAsync(stoppingToken);
                await Task.WhenAny(delay, wake);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _changeListener.MessageReceived -= OnScheduleChanged;
    }

    private void OnScheduleChanged(ScheduleChangeMessage message)
    {
        if (message.ChangeType == ScheduleChangeType.Deleted)
        {
            _lastRunAt.TryRemove(message.ScheduleId, out _);
        }

        // Best-effort wake-up: a pending signal already covers this change, so a races where
        // two messages arrive close together and both try to release is harmless to swallow.
        try
        {
            _wakeSignal.Release();
        }
        catch (SemaphoreFullException)
        {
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

    // Used by the dashboard's "Next Run" column: when this schedule's own trigger (interval or
    // cron) will next fire, based on the same in-memory last-run timestamp PollOnceAsync uses.
    // Deliberately ignores the allowed-day/allowed-time-of-day window — folding that in would mean
    // searching forward for the next valid window too, which is more precision than a dashboard
    // hint needs; the value can occasionally show a time that's technically outside the window.
    public DateTimeOffset? GetNextRunAt(ScheduleDefinition schedule)
    {
        var lastRun = _lastRunAt.TryGetValue(schedule.Id, out var lastRunValue) ? lastRunValue : (DateTimeOffset?)null;
        var now = DateTimeOffset.UtcNow;

        return schedule.ScheduleType switch
        {
            "interval" => (lastRun ?? now) + TimeSpan.FromSeconds(schedule.IntervalSeconds!.Value),
            "cron" => CronExpression.Parse(schedule.CronExpression!).GetNextOccurrence((lastRun ?? now).UtcDateTime, inclusive: false) is { } next
                ? new DateTimeOffset(next, TimeSpan.Zero)
                : null,
            _ => null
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
