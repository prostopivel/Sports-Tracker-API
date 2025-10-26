using FitnessTracker.API.Middleware;

namespace FitnessTracker.API.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="IApplicationBuilder"/> to register custom middleware components.
    /// Provides clean, readable methods for adding middleware to the request pipeline.
    /// </summary>
    public static class MiddlewareExtensions
    {
        /// <summary>
        /// Adds the <see cref="UserIdMiddleware"/> to the application pipeline.
        /// This middleware extracts and validates user ID from JWT tokens for authenticated requests.
        /// </summary>
        /// <returns>The application builder for chaining.</returns>
        public static IApplicationBuilder UseUserIdMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserIdMiddleware>();
        }

        /// <summary>
        /// Adds the <see cref="ExceptionHandlingMiddleware"/> to the application pipeline.
        /// This middleware provides global exception handling and structured error responses.
        /// </summary>
        /// <returns>The application builder for chaining.</returns>
        public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}