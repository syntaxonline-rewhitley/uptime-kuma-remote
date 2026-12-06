using Microsoft.AspNetCore.Mvc;
using UptimeKumaRemoteServices.Services;
using UptimeKumaRemoteServices.UnitOfWork;

namespace UptimeKumaRemoteServices.Controllers;

public record MonitorStatusResponse(int MonitorId, string MonitorName, string Status, DateTimeOffset? OccurredAt);

[Route("api/[controller]")]
[ApiController]
public class MonitorStatusController : ControllerBase
{
    private readonly MonitorUnitOfWork _monitorUnitOfWork;
    private readonly MonitorStatusRepository _statusRepository;

    public MonitorStatusController(MonitorUnitOfWork monitorUnitOfWork, MonitorStatusRepository statusRepository)
    {
        _monitorUnitOfWork = monitorUnitOfWork;
        _statusRepository = statusRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetMonitorStatusesAsync()
    {
        var monitors = await _monitorUnitOfWork.GetMonitorsAsync();
        var result = monitors.Select(monitor =>
        {
            var status = _statusRepository.GetStatus(monitor.Id);
            return new MonitorStatusResponse(
                monitor.Id,
                monitor.Name,
                status is null ? "unknown" : status.Result ? "up" : "down",
                status?.OccurredAt);
        });

        return Ok(result);
    }
}
