using FitnessTracker.Core.Extensions;
using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Core.Services;
using FitnessTracker.Infrastructure.Extensions;
using FitnessTracker.Shared.Models;

namespace FitnessTracker.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.Configure<DatabaseSettings>(
                builder.Configuration.GetSection(DatabaseSettings.SectionName));

            builder.Services.Configure<JwtSettings>(
                builder.Configuration.GetSection(JwtSettings.SectionName));

            builder.Services.AddDatabaseServices(builder.Configuration);
            builder.Services.AddJWTServices(builder.Configuration);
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

            app.MapControllers();
            app.Run();
        }
    }
}
