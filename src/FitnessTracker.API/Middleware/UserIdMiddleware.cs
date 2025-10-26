using System.Security.Claims;

namespace FitnessTracker.API.Middleware
{
    /// <summary>
    /// Middleware for extracting and validating user ID from JWT tokens in authenticated requests.
    /// Ensures that authenticated users have a valid user ID claim and makes it available to downstream components.
    /// </summary>
    public class UserIdMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<UserIdMiddleware> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserIdMiddleware"/> class.
        /// </summary>
        public UserIdMiddleware(RequestDelegate next, ILogger<UserIdMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Processes HTTP requests to extract and validate user ID from authentication tokens.
        /// </summary>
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