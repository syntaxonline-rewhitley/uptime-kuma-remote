using Microsoft.AspNetCore.Mvc;
using UptimeKumaRemoteServices.Logging;

namespace UptimeKumaRemoteServices.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ConsoleLogController : ControllerBase
{
    private readonly InMemoryConsoleLogRepository _repository;

    public ConsoleLogController(InMemoryConsoleLogRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult GetConsoleLogs()
    {
        return Ok(_repository.GetAll());
    }
}
