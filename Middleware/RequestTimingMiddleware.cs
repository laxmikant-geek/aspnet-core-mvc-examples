namespace AspNetCoreMvcExamples.Middleware;

// Logs every stage a request passes through so the pipeline order is visible.
public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        logger.LogInformation("--> {Method} {Path} entering MVC pipeline", context.Request.Method, context.Request.Path);
        await next(context);
        sw.Stop();
        logger.LogInformation("<-- {Method} {Path} responded {Status} in {Ms} ms",
            context.Request.Method, context.Request.Path, context.Response.StatusCode, sw.ElapsedMilliseconds);
    }
}
