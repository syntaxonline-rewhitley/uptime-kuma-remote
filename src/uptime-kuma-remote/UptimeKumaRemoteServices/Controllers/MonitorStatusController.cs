using Microsoft.AspNetCore.Mvc;
using UptimeKumaRemoteServices.Services;
using UptimeKumaRemoteServices.UnitOfWork;

namespace UptimeKumaRemoteServices.Controllers;

public record MonitorStatusResponse(int MonitorId, string MonitorName, string Status, DateTimeOffset? LastRunAt, DateTimeOffset? NextRunAt);

[Route("api/[controller]")]
[ApiController]
public class MonitorStatusController : ControllerBase
{
    private readonly MonitorUnitOfWork _monitorUnitOfWork;
    private readonly ScheduleUnitOfWork _scheduleUnitOfWork;
    private readonly MonitorStatusRepository _statusRepository;
    private readonly MonitorSchedulerBackgroundService _scheduler;

    public MonitorStatusController(
        MonitorUnitOfWork monitorUnitOfWork,
        ScheduleUnitOfWork scheduleUnitOfWork,
        MonitorStatusRepository statusRepository,
        MonitorSchedulerBackgroundService scheduler)
    {
        _monitorUnitOfWork = monitorUnitOfWork;
        _scheduleUnitOfWork = scheduleUnitOfWork;
        _statusRepository = statusRepository;
        _scheduler = scheduler;
    }

    [HttpGet]
    public async Task<IActionResult> GetMonitorStatusesAsync()
    {
        var monitors = await _monitorUnitOfWork.GetMonitorsAsync();
        var result = new List<MonitorStatusResponse>(monitors.Count);

        foreach (var monitor in monitors)
        {
            var status = _statusRepository.GetStatus(monitor.Id);

            // Next run is the earliest upcoming trigger across every enabled schedule this
            // monitor is attached to; monitors with no enabled schedule simply have none.
            var schedules = await _scheduleUnitOfWork.GetSchedulesAsync(monitorId: monitor.Id, enabled: true);
            var nextRunCandidates = schedules.Select(_scheduler.GetNextRunAt).Where(next => next is not null).Select(next => next!.Value).ToList();
            DateTimeOffset? nextRunAt = nextRunCandidates.Count > 0 ? nextRunCandidates.Min() : null;

            result.Add(new MonitorStatusResponse(
                monitor.Id,
                monitor.Name,
                status is null ? "unknown" : status.Result ? "up" : "down",
                status?.OccurredAt,
                nextRunAt));
        }

        return Ok(result);
    }
}
