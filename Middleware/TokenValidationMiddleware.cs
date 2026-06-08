namespace WebApiCopilot.Middleware;

public sealed class TokenValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenValidationMiddleware> _logger;

    public TokenValidationMiddleware(RequestDelegate next, ILogger<TokenValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip validation for certain paths
        if (IsExcludedPath(context.Request.Path))
        {
            await _next(context);
            return;
        }

        if (!TryGetValidToken(context, out var token))
        {
            _logger.LogWarning("Invalid or missing token in request to {Path}", context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid or missing authorization token" });
            return;
        }

        _logger.LogInformation("Valid token authenticated for {Path}", context.Request.Path);
        await _next(context);
    }

    private static bool TryGetValidToken(HttpContext context, out string token)
    {
        token = null!;

        if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            return false;
        }

        var authValue = authHeader.ToString();
        if (!authValue.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        token = authValue.Substring("Bearer ".Length).Trim();

        // Validate token format and content
        return !string.IsNullOrWhiteSpace(token) && IsValidToken(token);
    }

    private static bool IsValidToken(string token)
    {
        // Simple token validation: must be at least 32 characters
        // In production, validate against database or external service (e.g., JWT)
        return token.Length >= 32 && token.All(c => char.IsLetterOrDigit(c) || c == '-' || c == '_');
    }

    private static bool IsExcludedPath(PathString path)
    {
        // Paths that don't require authentication
        var excludedPaths = new[]
        {
            "/openapi",
            "/swagger",
            "/health",
        };

        return excludedPaths.Any(excluded => path.StartsWithSegments(excluded, StringComparison.OrdinalIgnoreCase));
    }
}
