using Microsoft.OpenApi.Models;

namespace FitnessTracker.API.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="IServiceCollection"/> to configure Swagger/OpenAPI services.
    /// Provides methods to set up API documentation with JWT authentication support.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers Swagger/OpenAPI services for API documentation and exploration.
        /// Configures Swagger with JWT Bearer authentication support for testing protected endpoints.
        /// </summary>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddSwaggerServices(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "FitnessTracker API",
                    Version = "v1",
                    Description = "FitnessTracker API Documentation"
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            return services;
        }
    }
}