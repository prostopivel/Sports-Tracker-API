using FitnessTracker.Core.Entities;
using FitnessTracker.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Infrastructure.Data
{
    /// <summary>
    /// The main database context for the FitnessTracker application.
    /// Inherits from <see cref="DbContext"/> to provide data access for domain entities.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationDbContext"/> class.
        /// </summary>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="DbSet{TEntity}"/> for <see cref="Workout"/> entities.
        /// Represents the collection of all workouts in the database.
        /// </summary>
        public DbSet<Workout> Workouts => Set<Workout>();

        /// <summary>
        /// Gets or sets the <see cref="DbSet{TEntity}"/> for <see cref="User"/> entities.
        /// Represents the collection of all users in the database.
        /// </summary>
        public DbSet<User> Users => Set<User>();

        /// <summary>
        /// Configures the model that was discovered by convention from the entity types.
        /// Applies entity configurations from the <see cref="Configurations"/> namespace.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new WorkoutConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
        }
    }
}