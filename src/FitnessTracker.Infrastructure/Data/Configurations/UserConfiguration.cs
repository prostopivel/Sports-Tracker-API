using FitnessTracker.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitnessTracker.Infrastructure.Data.Configurations
{
    internal class UserConfiguration : IEntityTypeConfiguration<User>
    {
        private const int MAX_ID_LENGTH = 36;
        private const int MAX_USERNAME_LENGTH = 50;
        private const int MAX_EMAIL_LENGTH = 100;
        private const int MAX_PASSWORD_HASH_LENGTH = 255;
        private const string DEFAULT_CREATED_AT_VALUE = "NOW()";

        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                .IsRequired()
                .HasMaxLength(MAX_ID_LENGTH)
                .ValueGeneratedOnAdd();

            builder.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(MAX_USERNAME_LENGTH);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(MAX_EMAIL_LENGTH);

            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(MAX_PASSWORD_HASH_LENGTH);

            builder.Property(u => u.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql(DEFAULT_CREATED_AT_VALUE);

            builder.HasIndex(u => u.Username)
                .IsUnique();

            builder.HasIndex(u => u.Email)
                .IsUnique();

            builder.HasMany<Workout>()
                .WithOne()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
