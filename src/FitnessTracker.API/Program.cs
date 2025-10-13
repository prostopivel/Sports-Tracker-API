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
            builder.Services.AddSwaggerGen();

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

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseStaticFiles();

            app.UseUserIdMiddleware();
            app.UseExceptionHandling();

            app.MapControllers();
            app.Run();
        }
    }
}
