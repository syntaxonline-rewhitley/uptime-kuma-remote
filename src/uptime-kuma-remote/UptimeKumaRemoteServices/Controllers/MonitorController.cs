using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UptimeKumaRemoteServices.Abstractions;
using UptimeKumaRemoteServices.Commands;
using UptimeKumaRemoteServices.Repository;
using UptimeKumaRemoteServices.UnitOfWork;

namespace UptimeKumaRemoteServices.Controllers;

[Route("api/[controller]")]
[ApiController]
[MonitorExceptionFilter]
public class MonitorController : ControllerBase
{
    private readonly MonitorUnitOfWork _monitorUnitOfWork;


    public MonitorController(MonitorUnitOfWork monitorUnitOfWork)
    {
        _monitorUnitOfWork = monitorUnitOfWork;
    }

    [HttpPost]
    public async Task<IActionResult> CreateMonitorAsync(MonitorDefinition monitorDefinition)
    {
        var result = await _monitorUnitOfWork.CreateMonitorAsync(monitorDefinition);
        return CreatedAtRoute("GetMonitor", new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetMonitorsAsync()
    {
        var result = await _monitorUnitOfWork.GetMonitorsAsync();
        return Ok(result);
    }

    [HttpGet("{id}", Name = "GetMonitor")]
    public async Task<IActionResult> GetMonitorAsync(int id)
    {
        var result = await _monitorUnitOfWork.GetMonitorAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMonitorAsync(int id, MonitorDefinition monitorDefinition)
    {
        var result = await _monitorUnitOfWork.UpdateMonitoryAsync(id, monitorDefinition);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMonitorAsync(int id)
    {
        var deleted = await _monitorUnitOfWork.DeleteMonitorAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id}/execute")]
    public async Task<IActionResult> ExecuteMonitorCommandAsync(int id)
    {
        var result = await _monitorUnitOfWork.ExecuteMonitorCommandAsync(id);
        return Ok(result);
    }
}
