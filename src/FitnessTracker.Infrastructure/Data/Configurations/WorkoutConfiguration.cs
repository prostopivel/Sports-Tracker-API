using FitnessTracker.Core.Entities;
using FitnessTracker.Infrastructure.Data.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FitnessTracker.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Configures the database mapping and constraints for the <see cref="Workout"/> entity.
    /// Implements <see cref="IEntityTypeConfiguration{TEntity}"/> to define Entity Framework Core model configuration.
    /// </summary>
    internal class WorkoutConfiguration : IEntityTypeConfiguration<Workout>
    {
        private const int MAX_ID_LENGTH = 36;
        private const int MAX_USER_ID_LENGTH = 36;
        private const int MAX_TITLE_LENGTH = 200;

        /// <summary>
        /// Configures the entity mapping, properties, conversions, and indexes for the Workout entity.
        /// </summary>
        public void Configure(EntityTypeBuilder<Workout> builder)
        {
            builder.HasKey(w => w.Id);

            builder.Property(w => w.Id)
                .IsRequired()
                .HasMaxLength(MAX_ID_LENGTH)
                .ValueGeneratedOnAdd();

            builder.Property(w => w.UserId)
                .IsRequired()
                .HasMaxLength(MAX_USER_ID_LENGTH);

            builder.Property(w => w.Title)
                .IsRequired()
                .HasMaxLength(MAX_TITLE_LENGTH);

            builder.Property(w => w.Type)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(w => w.Exercises)
                .HasConversion(new JsonValueConverter<List<Exercise>>())
                .HasColumnType("jsonb");

            builder.Property(w => w.ProgressPhotos)
                .HasConversion(new JsonValueConverter<List<string>>())
                .HasColumnType("jsonb");

            builder.Property(w => w.Duration)
                .HasConversion<TimeSpanToTicksConverter>()
                .IsRequired();

            builder.Property(w => w.CaloriesBurned)
                .IsRequired();

            builder.Property(w => w.WorkoutDate)
                .IsRequired();

            builder.Property(w => w.CreatedAt)
                .IsRequired();

            builder.HasIndex(w => w.UserId);
            builder.HasIndex(w => w.WorkoutDate);
            builder.HasIndex(w => w.Type);
        }
    }
}