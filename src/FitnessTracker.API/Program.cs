using FitnessTracker.API.Extensions;
using FitnessTracker.Application.Facades;
using FitnessTracker.Application.Mapping;
using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Core.Services;
using FitnessTracker.Infrastructure.Extensions;
using FitnessTracker.Infrastructure.Services;
using FitnessTracker.Shared.Models;
using FluentValidation;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Extensions;
using Swashbuckle.AspNetCore.Swagger;

namespace FitnessTracker.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddLogging();
            builder.Services.AddControllers();
            builder.Services.AddValidatorsFromAssemblyContaining<Program>();
            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<WorkoutMappingProfile>();
            });

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerServices();

            builder.Services.Configure<DatabaseSettings>(
                builder.Configuration.GetSection(DatabaseSettings.SECTION_NAME));
            builder.Services.Configure<JwtSettings>(
                builder.Configuration.GetSection(JwtSettings.SECTION_NAME));
            builder.Services.Configure<FileStorageSettings>(
                builder.Configuration.GetSection(FileStorageSettings.SECTION_NAME));

            builder.Services.AddDatabaseServices(builder.Configuration);

            builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
            builder.Services.AddJwtServices(builder.Configuration);
            builder.Services.AddScoped<IAuthService, AuthService>();

            builder.Services.AddScoped<IFileStorageService, FileStorageService>();
            builder.Services.AddScoped<IAdvancedOperationsService, AdvancedOperationsService>();
            builder.Services.AddScoped<IWorkoutService, WorkoutService>();
            builder.Services.AddScoped<WorkoutsFacade>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowAnyOrigin()
                          .WithExposedHeaders("Content-Disposition");
                });
            });

            var app = builder.Build();

            app.UseCors("AllowAll");

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "FitnessTracker API v1");
                    c.RoutePrefix = "swagger";

                    c.ConfigObject.AdditionalItems["requestInterceptor"] =
                        "function(request) { return request; }";

                });
            }

            //app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseExceptionHandling();
            app.UseUserIdMiddleware();

            app.MapControllers();

            app.MapGet("/health", () => "API is running");

            app.MapGet("/", () => Results.Redirect("/swagger"));

            app.MapGet("/swagger/v1/swagger.json", async (HttpContext context) =>
            {
                var swaggerProvider = context.RequestServices.GetRequiredService<ISwaggerProvider>();
                var swagger = swaggerProvider.GetSwagger("v1");

                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(swagger.SerializeAsJson(OpenApiSpecVersion.OpenApi3_0));
            }).ExcludeFromDescription();

            app.Run();
        }
    }
}