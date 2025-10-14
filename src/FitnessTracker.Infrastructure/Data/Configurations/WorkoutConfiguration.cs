using FitnessTracker.Core.Entities;
using FitnessTracker.Infrastructure.Data.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FitnessTracker.Infrastructure.Data.Configurations
{
    internal class WorkoutConfiguration : IEntityTypeConfiguration<Workout>
    {
        public void Configure(EntityTypeBuilder<Workout> builder)
        {
            builder.HasKey(w => w.Id);

            builder.Property(w => w.Id)
                .IsRequired()
                .HasMaxLength(36)
                .ValueGeneratedOnAdd();

            builder.Property(w => w.UserId)
                .IsRequired()
                .HasMaxLength(36);

            builder.Property(w => w.Title)
                .IsRequired()
                .HasMaxLength(200);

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
