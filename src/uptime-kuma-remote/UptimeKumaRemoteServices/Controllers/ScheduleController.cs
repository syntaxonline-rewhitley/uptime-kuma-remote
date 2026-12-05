using Microsoft.AspNetCore.Mvc;
using UptimeKumaRemoteServices.Repository;
using UptimeKumaRemoteServices.UnitOfWork;

namespace UptimeKumaRemoteServices.Controllers;

[Route("api/[controller]")]
[ApiController]
[MonitorExceptionFilter]
public class ScheduleController : ControllerBase
{
    private readonly ScheduleUnitOfWork _scheduleUnitOfWork;

    public ScheduleController(ScheduleUnitOfWork scheduleUnitOfWork)
    {
        _scheduleUnitOfWork = scheduleUnitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> GetSchedulesAsync([FromQuery] int? monitorId, [FromQuery] bool? enabled)
    {
        var result = await _scheduleUnitOfWork.GetSchedulesAsync(monitorId, enabled);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateScheduleAsync(ScheduleDefinition scheduleDefinition)
    {
        var result = await _scheduleUnitOfWork.CreateScheduleAsync(scheduleDefinition);
        return CreatedAtRoute("GetSchedule", new { id = result.Id }, result);
    }


    [HttpPost("{scheduleid}/monitors")]
    public async Task<IActionResult> AddMonitorToScheduleAsync(int scheduleid, int monitorId)
    {
        var result = await _scheduleUnitOfWork.AddMonitorToScheduleAsync(scheduleid, monitorId);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{scheduleid}/monitors")]
    public async Task<IActionResult> GetScheduleMonitorsAsync(int scheduleid)
    {
        var result = await _scheduleUnitOfWork.GetScheduleMonitorsAsync(scheduleid);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{scheduleid}/monitors/{monitorId}")]
    public async Task<IActionResult> RemoveMonitorFromScheduleAsync(int scheduleid, int monitorId)
    {
        var removed = await _scheduleUnitOfWork.RemoveMonitorFromScheduleAsync(scheduleid, monitorId);
        return removed ? NoContent() : NotFound();
    }


    [HttpGet("{id}", Name = "GetSchedule")]
    public async Task<IActionResult> GetScheduleAsync(int id)
    {
        var result = await _scheduleUnitOfWork.GetScheduleAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateScheduleAsync(int id, ScheduleDefinition scheduleDefinition)
    {
        var result = await _scheduleUnitOfWork.UpdateScheduleAsync(id, scheduleDefinition);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteScheduleAsync(int id)
    {
        var deleted = await _scheduleUnitOfWork.DeleteScheduleAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
