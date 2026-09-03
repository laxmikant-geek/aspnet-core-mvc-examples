using Microsoft.AspNetCore.Mvc.Filters;

namespace RequestLifeCycle.Filters;

// An action filter runs INSIDE endpoint execution, immediately around the
// action method - after model binding, before/after the action runs.
public class LogActionFilter(ILogger<LogActionFilter> logger) : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        logger.LogInformation("Executing {Action} with {Count} argument(s)",
            context.ActionDescriptor.DisplayName,
            context.ActionArguments.Count);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        logger.LogInformation("Executed {Action}, result: {Result}",
            context.ActionDescriptor.DisplayName,
            context.Result?.GetType().Name ?? "none");
    }
}
