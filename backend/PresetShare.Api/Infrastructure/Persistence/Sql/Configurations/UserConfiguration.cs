using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PresetShare.Api.Domain.Users;

namespace PresetShare.Api.Infrastructure.Persistence.Sql.Configurations
{
    public sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(user => user.Id);

            builder.Property(user => user.Email)
                .IsRequired()
                .HasMaxLength(256);

            builder.HasIndex(user => user.Email)
                .IsUnique();

            builder.Property(user => user.PasswordHash)
                .IsRequired();

            builder.Property(user => user.UserName)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(user => user.UserName)
                .IsUnique();

            builder.Property(user => user.UserRole)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue(UserRoles.User);

            builder.Property(user => user.CreatedAt)
                .IsRequired();
        }
    }
}
