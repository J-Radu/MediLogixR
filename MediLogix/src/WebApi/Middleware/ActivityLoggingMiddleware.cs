namespace MediLogix.src.WebApi.Middleware;


public class ActivityLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ActivityLoggingMiddleware> _logger;

    public ActivityLoggingMiddleware(
        RequestDelegate next,
        ILogger<ActivityLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip logging for non-API endpoints
        if (!context.Request.Path.StartsWithSegments("/api") ||
            context.Request.Path.StartsWithSegments("/api/health"))
        {
            await _next(context);
            return;
        }

        string userId = "anonymous";
        string userName = "Anonymous";

        if (context.User?.Identity?.IsAuthenticated == true)
        {
            var nameIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
            var nameClaim = context.User.FindFirst(ClaimTypes.Name);
            var emailClaim = context.User.FindFirst(ClaimTypes.Email);
            var firstNameClaim = context.User.FindFirst("FirstName");
            var lastNameClaim = context.User.FindFirst("LastName");

            if (nameIdClaim != null)
            {
                userId = nameIdClaim.Value;
            }

            if (firstNameClaim != null && lastNameClaim != null)
            {
                userName = $"{firstNameClaim.Value} {lastNameClaim.Value}";
            }
            else if (nameClaim != null)
            {
                userName = nameClaim.Value;
            }
            else if (emailClaim != null)
            {
                userName = emailClaim.Value;
            }
        }

        var requestPath = context.Request.Path.ToString();
        var requestMethod = context.Request.Method;
        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var timestamp = DateTime.UtcNow;

        var originalBodyStream = context.Response.Body;

        try
        {
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            _logger.LogInformation(
                "User {UserName} ({UserId}) performed {Method} {Path} from IP {IpAddress} at {Timestamp} - Status: {StatusCode}",
                userName,
                userId,
                requestMethod,
                requestPath,
                ipAddress,
                timestamp,
                context.Response.StatusCode);

            // TODO: Publish ActivityLoggedIntegrationEvent to Audit module via EventBus

            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in activity logging middleware");
            throw;
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }
}


public static class ActivityLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseActivityLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ActivityLoggingMiddleware>();
    }
}
