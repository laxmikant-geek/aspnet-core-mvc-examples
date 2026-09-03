using System.Diagnostics;

namespace RequestLifeCycle.Middleware;

// A conventional middleware component. Code before `await next` runs on the
// way in; code after it runs on the way out, as the response unwinds.
public class RequestTimingMiddleware(
    RequestDelegate next,
    ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var start = Stopwatch.GetTimestamp();

        await next(context); // hand off to the rest of the pipeline

        var elapsed = Stopwatch.GetElapsedTime(start);
        context.Response.Headers["X-Response-Time-ms"] =
            elapsed.TotalMilliseconds.ToString("F1");

        logger.LogInformation("{Method} {Path} took {Ms} ms",
            context.Request.Method,
            context.Request.Path,
            elapsed.TotalMilliseconds);
    }
}
