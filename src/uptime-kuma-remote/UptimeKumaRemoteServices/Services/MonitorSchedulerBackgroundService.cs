using System.Collections.Concurrent;
using UptimeKumaRemoteServices.Repository;
using UptimeKumaRemoteServices.UnitOfWork;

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
            var isDue = !_lastRunAt.TryGetValue(schedule.Id, out var lastRun)
                || now - lastRun >= TimeSpan.FromSeconds(schedule.IntervalSeconds);

            if (isDue)
            {
                // Mark as run now, before executing, so a slow run doesn't get re-triggered on the next tick.
                _lastRunAt[schedule.Id] = now;
                dueSchedules.Add(schedule);
            }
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
}
