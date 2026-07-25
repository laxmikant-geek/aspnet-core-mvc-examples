using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AspNetCoreMvcExamples.Filters;

// Action filter: logs before/after every action it decorates.
public class AuditActionFilter(ILogger<AuditActionFilter> logger) : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context) =>
        logger.LogInformation("[audit] executing {Action} args={Args}",
            context.ActionDescriptor.DisplayName,
            string.Join(",", context.ActionArguments.Select(a => $"{a.Key}={a.Value}")));

    public void OnActionExecuted(ActionExecutedContext context) =>
        logger.LogInformation("[audit] executed {Action} result={Result}",
            context.ActionDescriptor.DisplayName, context.Result?.GetType().Name);
}

// Exception filter: turns unhandled exceptions into a friendly ProblemDetails response.
public class DemoExceptionFilter(ILogger<DemoExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        logger.LogError(context.Exception, "[exception-filter] {Message}", context.Exception.Message);
        context.Result = new ObjectResult(new ProblemDetails
        {
            Title = "Something went wrong handling your request.",
            Status = StatusCodes.Status500InternalServerError,
            Detail = context.Exception.Message,
        })
        { StatusCode = StatusCodes.Status500InternalServerError };
        context.ExceptionHandled = true;
    }
}

// Result filter: stamps a response header just before the result executes.
public class ServerStampResultFilter : IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context) =>
        context.HttpContext.Response.Headers["X-Served-By"] = "AspNetCoreMvcExamples";

    public void OnResultExecuted(ResultExecutedContext context) { }
}
