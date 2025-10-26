using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FitnessTracker.Infrastructure.Data
{
    /// <summary>
    /// Factory class for creating <see cref="ApplicationDbContext"/> instances at design time.
    /// Implements <see cref="IDesignTimeDbContextFactory{TContext}"/> to enable EF Core tools
    /// (migrations, scaffolding) to create DbContext instances.
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        private const string DEFAULT_CONNECTION_STRING = "Host=localhost;Database=fitnesstracker;Username=postgres;Password=postgres;Port=5433";

        /// <summary>
        /// Creates a new instance of <see cref="ApplicationDbContext"/> for design-time operations.
        /// Attempts to read connection string from appsettings.json, falls back to default if not found.
        /// </summary>
        /// <returns>A configured instance of <see cref="ApplicationDbContext"/>.</returns>
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var basePath = Path.GetFullPath(Path.Combine(
                Directory.GetCurrentDirectory(),
                "..", "FitnessTracker.API"));

            if (!Directory.Exists(basePath))
            {
                return CreateDbContextWithDirectConnection();
            }

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? DEFAULT_CONNECTION_STRING;

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseNpgsql(connectionString);
            return new ApplicationDbContext(optionsBuilder.Options);
        }

        private ApplicationDbContext CreateDbContextWithDirectConnection()
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            var connectionString = DEFAULT_CONNECTION_STRING;
            optionsBuilder.UseNpgsql(connectionString);
            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}