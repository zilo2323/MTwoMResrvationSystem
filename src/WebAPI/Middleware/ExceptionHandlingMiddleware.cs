using MTwoMResrvationSystem.Application.Common.Exceptions;
using MTwoMResrvationSystem.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace MTwoMResrvationSystem.WebAPI.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, errors) = exception switch
        {
            ValidationException ve   => (HttpStatusCode.UnprocessableEntity, "Validation Error", (object)ve.Errors),
            NotFoundException        => (HttpStatusCode.NotFound, exception.Message, (object?)null),
            BusinessRuleException    => (HttpStatusCode.Conflict, exception.Message, (object?)null),
            _                        => (HttpStatusCode.InternalServerError, "An unexpected error occurred.", (object?)null)
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled exception");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new { title, status = (int)statusCode, errors };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
