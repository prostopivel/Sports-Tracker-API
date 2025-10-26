using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Infrastructure.Data;
using FitnessTracker.Infrastructure.Repositories;
using FitnessTracker.Infrastructure.Services;
using FitnessTracker.Shared.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace FitnessTracker.Infrastructure.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="IServiceCollection"/> to configure infrastructure services.
    /// Provides methods to register database, authentication, and other infrastructure-related services.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        private const string DEFAULT_SECRET = "super-puper-secret-1234-by-pavel";

        /// <summary>
        /// Registers database-related services including Entity Framework context and repositories.
        /// Configures PostgreSQL with retry policies and command timeouts from <see cref="DatabaseSettings"/>.
        /// </summary>
        /// <returns>The service collection for chaining.</returns>
        /// <exception cref="InvalidOperationException"/>
        public static IServiceCollection AddDatabaseServices(this IServiceCollection services,
            IConfiguration configuration)
        {
            var databaseSettings = configuration.GetSection(DatabaseSettings.SECTION_NAME)
                .Get<DatabaseSettings>()
                    ?? throw new InvalidOperationException("DatabaseSettings not configured");

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseNpgsql(databaseSettings.ConnectionString, npgsqlOptions =>
                {
                    npgsqlOptions.CommandTimeout(databaseSettings.CommandTimeout);

                    if (databaseSettings.EnableRetryOnFailure)
                    {
                        npgsqlOptions.EnableRetryOnFailure(
                            maxRetryCount: databaseSettings.MaxRetryCount,
                            maxRetryDelay: TimeSpan.FromSeconds(databaseSettings.MaxRetrySecondsDelay),
                            errorCodesToAdd: null);
                    }
                });
            });

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IWorkoutRepository, WorkoutRepository>();

            return services;
        }

        /// <summary>
        /// Registers JWT authentication services and related dependencies.
        /// Configures JWT bearer authentication with validation parameters from <see cref="JwtSettings"/>.
        /// </summary>
        /// <returns>The service collection for chaining.</returns>
        /// <exception cref="InvalidOperationException"/>
        public static IServiceCollection AddJwtServices(this IServiceCollection services,
            IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection(JwtSettings.SECTION_NAME)
                .Get<JwtSettings>()
                    ?? throw new InvalidOperationException("JWTSettings not configured");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings?.Issuer,
                        ValidAudience = jwtSettings?.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtSettings?.Secret ?? DEFAULT_SECRET))
                    };
                });

            services.AddScoped<IClaimsProvider, UserClaimsProvider>();
            services.AddScoped<ISigningCredentialsProvider, SymmetricSigningCredentialsProvider>();
            services.AddScoped<IJwtService, JwtService>();

            return services;
        }
    }
}