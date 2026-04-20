namespace Sigecur.Api.Presentation.Middleware;

public sealed class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var start = DateTime.UtcNow;
        await next(context);
        var elapsed = (DateTime.UtcNow - start).TotalMilliseconds;

        logger.LogInformation("{Method} {Path} → {Status} ({Elapsed:F0}ms)",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            elapsed);
    }
}
