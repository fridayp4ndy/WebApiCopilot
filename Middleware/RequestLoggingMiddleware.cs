namespace WebApiCopilot.Middleware;

public sealed class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var method = context.Request.Method;
        var path = context.Request.Path;

        var startTime = DateTime.UtcNow;

        try
        {
            await _next(context);
        }
        finally
        {
            var statusCode = context.Response.StatusCode;
            var duration = DateTime.UtcNow - startTime;

            LogRequest(method, path, statusCode, duration);
        }
    }

    private void LogRequest(string method, PathString path, int statusCode, TimeSpan duration)
    {
        var logLevel = statusCode >= 500 ? LogLevel.Error :
                       statusCode >= 400 ? LogLevel.Warning :
                       LogLevel.Information;

        _logger.Log(logLevel,
            "HTTP {Method} {Path} - Status: {StatusCode} - Duration: {DurationMs}ms",
            method, path, statusCode, duration.TotalMilliseconds);
    }
}
