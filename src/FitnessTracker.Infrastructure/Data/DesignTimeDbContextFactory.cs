using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace FitnessTracker.Infrastructure.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        private const string HOST_CONNECTION_STRING = "Host=localhost;Database=fitnesstracker;Username=postgres;Password=postgres;Port=5433";
        private const string CONTAINER_CONNECTION_STRING = "Host=postgres;Database=fitnesstracker;Username=postgres;Password=postgres;Port=5432";

        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var basePath = Path.GetFullPath(Path.Combine(
                Directory.GetCurrentDirectory(),
                "..", "FitnessTracker.API"));

            if (Directory.Exists(basePath))
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(basePath)
                    .AddJsonFile("appsettings.json")
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection")
                    ?? HOST_CONNECTION_STRING;

                Console.WriteLine($"Using connection string: {connectionString}");

                var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
                optionsBuilder.UseNpgsql(connectionString, options =>
                    options.MigrationsAssembly("FitnessTracker.Infrastructure"));
                return new ApplicationDbContext(optionsBuilder.Options);
            }

            return CreateDbContextWithAutoConnection();
        }

        private ApplicationDbContext CreateDbContextWithAutoConnection()
        {
            var connectionString = IsRunningInContainer() ? CONTAINER_CONNECTION_STRING : HOST_CONNECTION_STRING;
            
            Console.WriteLine($"Auto-detected connection string: {connectionString}");

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseNpgsql(connectionString, options =>
                options.MigrationsAssembly("FitnessTracker.Infrastructure"));
            return new ApplicationDbContext(optionsBuilder.Options);
        }

        private bool IsRunningInContainer()
        {
            return Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true"
                || File.Exists("/.dockerenv");
        }
    }
}