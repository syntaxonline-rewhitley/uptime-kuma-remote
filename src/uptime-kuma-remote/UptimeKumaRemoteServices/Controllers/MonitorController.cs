using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UptimeKumaRemoteServices.Commands;

namespace UptimeKumaRemoteServices.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MonitorController : ControllerBase
{
    private readonly ICommandHandler<MonitorCommand, MonitorResult> _commandHandler;

    public MonitorController(ICommandHandler<MonitorCommand, MonitorResult> commandHandler)
    {
        _commandHandler = commandHandler;
    }
    [HttpPost("execute")]
    public async Task<IActionResult> ExecuteMonitorCommandAsync(string monitorType)
    {
        var command = new MonitorCommand
        {
            MonitorType = monitorType
        };
        var result = await _commandHandler.HandleAsync(command);
        return Ok(result);
    }
}
