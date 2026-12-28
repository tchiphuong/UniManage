using FluentValidation;
using System.Net;
using System.Text;
using System.Text.Json;
using UniManage.Shared.Domain.Models;
using UniManage.Shared.Infrastructure.Utilities;
using UniManage.Shared.Resource;

namespace UniManage.WebApi.Middleware;

/// <summary>
/// Global exception handling middleware returning consistent camelCase ApiResponse payloads.
/// Never exposes stack traces, SQL errors, or raw exception messages to clients.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of ExceptionHandlingMiddleware
    /// </summary>
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Invokes the middleware and converts unhandled exceptions into safe ApiResponse objects
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException validationEx)
        {
            var fieldErrors = validationEx.Errors
                .GroupBy(e => e.PropertyName)
                .Select(g => new FieldError(g.Key, g.Select(e => e.ErrorMessage).Distinct().ToList()))
                .ToList();

            var response = ResponseHelper.ValidationError<object>(fieldErrors);
            response.TraceId = context.TraceIdentifier;

            await WriteJsonResponseAsync(context, HttpStatusCode.BadRequest, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for TraceId {TraceId}", context.TraceIdentifier);

            var response = ResponseHelper.Error<object>(CoreResource.common_exceptionOccurred);
            response.TraceId = context.TraceIdentifier;

            await WriteJsonResponseAsync(context, HttpStatusCode.InternalServerError, response);
        }
    }

    private static async Task WriteJsonResponseAsync<T>(HttpContext context, HttpStatusCode statusCode, ApiResponse<T> response)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        var json = JsonSerializer.Serialize(response, JsonOptions);
        await context.Response.WriteAsync(json, Encoding.UTF8);
    }
}
