using System.Security.Claims;

namespace FitnessTracker.API.Middleware
{
    public class UserIdMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<UserIdMiddleware> _logger;

        public UserIdMiddleware(RequestDelegate next, ILogger<UserIdMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!(context.User?.Identity?.IsAuthenticated ?? false))
            {
                _logger.LogInformation("UserIdMiddleware: Processing request for {Path}", context.Request.Path);
                await _next(context);
                return;
            }

            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("User is authenticated but UserId is missing in token");
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "You haven't got access to this information",
                    error = "UserId not found in token"
                });
                return;
            }

            context.Items["UserId"] = userId;

            await _next(context);
        }
    }
}
