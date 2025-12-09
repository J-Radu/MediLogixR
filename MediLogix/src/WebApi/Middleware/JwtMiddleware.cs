namespace MediLogix.src.WebApi.Middleware;

public class JwtMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<JwtMiddleware> _logger;

    public JwtMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<JwtMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var authHeader = context.Request.Headers["Authorization"].ToString();

        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var tokenPart = authHeader.Substring("Bearer ".Length).Trim();

            // Handle double Bearer prefix issue
            if (tokenPart.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                tokenPart = tokenPart.Substring("Bearer ".Length).Trim();
                _logger.LogInformation("Detected and removed duplicate 'Bearer' prefix");
            }

            try
            {
                var handler = new JwtSecurityTokenHandler();
                if (handler.CanReadToken(tokenPart))
                {
                    var jwtToken = handler.ReadJwtToken(tokenPart);

                    var claims = jwtToken.Claims.ToList();
                    var identity = new ClaimsIdentity(claims, "JWT");
                    var principal = new ClaimsPrincipal(identity);

                    context.User = principal;
                    _logger.LogDebug("JWT token processed successfully");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing JWT token: {Message}", ex.Message);
            }
        }

        await _next(context);
    }
}

public static class JwtMiddlewareExtensions
{
    public static IApplicationBuilder UseJwtValidation(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<JwtMiddleware>();
    }
}
