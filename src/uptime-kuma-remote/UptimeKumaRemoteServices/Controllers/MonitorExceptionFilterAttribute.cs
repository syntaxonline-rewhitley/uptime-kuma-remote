using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using UptimeKumaRemoteServices.Common;

namespace UptimeKumaRemoteServices.Controllers;

public class MonitorExceptionFilterAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        IActionResult? result = context.Exception switch
        {
            MonitorValidationException ex => new ObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid monitor",
                Detail = ex.Message
            })
            { StatusCode = StatusCodes.Status400BadRequest },
            KeyNotFoundException => new NotFoundResult(),
            _ => null
        };

        if (result is not null)
        {
            context.Result = result;
            context.ExceptionHandled = true;
        }
    }
}
