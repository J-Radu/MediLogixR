using System.Net;
using System.Text.Json;
using MediLogix.src.Shared.Common.Exceptions;
using ValidationException = MediLogix.src.Shared.Common.Exceptions.ValidationException;

namespace MediLogix.src.WebApi.Middleware;


public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                JsonSerializer.Serialize(new
                {
                    error = "Validation failed",
                    errors = validationEx.Errors
                })
            ),
            NotFoundException notFoundEx => (
                HttpStatusCode.NotFound,
                JsonSerializer.Serialize(new
                {
                    error = notFoundEx.Message
                })
            ),
            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                JsonSerializer.Serialize(new
                {
                    error = "Unauthorized access"
                })
            ),
            _ => (
                HttpStatusCode.InternalServerError,
                JsonSerializer.Serialize(new
                {
                    error = "An internal server error occurred. Please try again later."
                })
            )
        };

        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsync(message);
    }
}
