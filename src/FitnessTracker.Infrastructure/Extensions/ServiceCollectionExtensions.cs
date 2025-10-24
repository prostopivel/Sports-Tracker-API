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
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDatabaseServices(this IServiceCollection services,
            IConfiguration configuration)
        {
            var databaseSettings = configuration.GetSection(DatabaseSettings.SectionName)
                .Get<DatabaseSettings>() ?? throw new InvalidOperationException("DatabaseSettings not configured");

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

        public static IServiceCollection AddJwtServices(this IServiceCollection services,
            IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection(JwtSettings.SectionName)
                .Get<JwtSettings>() ?? throw new InvalidOperationException("JWTSettings not configured");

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
                            Encoding.UTF8.GetBytes(jwtSettings?.Secret ?? string.Empty))
                    };
                });

            services.AddScoped<IJwtService, JwtService>();

            return services;
        }
    }
}
