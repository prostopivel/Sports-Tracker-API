using FitnessTracker.API.Extensions;
using FitnessTracker.Core.Extensions;
using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Core.Services;
using FitnessTracker.Infrastructure.Extensions;
using FitnessTracker.Infrastructure.Services;
using FitnessTracker.Shared.Models;
using FluentValidation;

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
            builder.Services.AddAutoMapper(c => c.AddMaps(typeof(Program).Assembly));

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerServices();

            builder.Services.Configure<DatabaseSettings>(
                builder.Configuration.GetSection(DatabaseSettings.SectionName));
            builder.Services.Configure<JwtSettings>(
                builder.Configuration.GetSection(JwtSettings.SectionName));
            builder.Services.Configure<FileStorageSettings>(
                builder.Configuration.GetSection(FileStorageSettings.SectionName));

            builder.Services.AddDatabaseServices(builder.Configuration);
            builder.Services.AddAuthServices(builder.Configuration);

            builder.Services.AddScoped<IFileStorageService, FileStorageService>();
            builder.Services.AddScoped<IWorkoutService, WorkoutService>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowAnyOrigin();
                });
            });

            var app = builder.Build();

            app.UseCors("AllowAll");

            app.UseExceptionHandling();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "FitnessTracker API v1");
                    c.RoutePrefix = "swagger";
                });
            }

            //app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseUserIdMiddleware();

            app.MapControllers();

            app.MapGet("/health", () => "API is running");

            app.MapGet("/", () => Results.Redirect("/swagger"));

            app.Run();
        }
    }
}