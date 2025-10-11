using FitnessTracker.Core.Entities;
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
                .HasMaxLength(36);

            builder.Property(w => w.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(w => w.Type)
                .HasConversion<string>() // WorkoutType -> string
                .IsRequired();

            builder.Property(w => w.Exercises)
                .HasColumnType("jsonb") // List<Exercise> -> JSON
                .IsRequired();

            builder.Property(w => w.ProgressPhotos)
                .HasColumnType("jsonb");

            builder.Property(w => w.Duration)
                .HasConversion<TimeSpanToTicksConverter>(); // TimeSpan -> Ticks

            builder.HasIndex(w => w.UserId);
            builder.HasIndex(w => w.WorkoutDate);
        }
    }
}
