namespace UniManage.WebApi.Middleware;

/// <summary>
/// Middleware that ensures every request and response shares a single Correlation ID.
/// Reuses incoming X-Correlation-Id header if provided, otherwise generates a new one.
/// </summary>
public sealed class CorrelationIdMiddleware
{
    /// <summary>
    /// Standard header name for distributed tracing correlation ID
    /// </summary>
    public const string HeaderName = "X-Correlation-Id";

    private readonly RequestDelegate _next;

    /// <summary>
    /// Initializes a new instance of CorrelationIdMiddleware
    /// </summary>
    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    /// <summary>
    /// Assigns correlation ID to TraceIdentifier and appends it to the response headers
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers[HeaderName].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(correlationId))
        {
            correlationId = Guid.NewGuid().ToString("N");
            context.Request.Headers[HeaderName] = correlationId;
        }

        context.TraceIdentifier = correlationId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
