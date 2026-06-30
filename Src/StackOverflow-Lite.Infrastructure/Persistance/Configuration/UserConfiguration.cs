using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StackOverflow_Lite.Domain.Entities;
using StackOverflow_Lite.Infrastructure.Persistance.Identity;

namespace StackOverflow_Lite.Infrastructure.Persistance.Configuration;

/// <summary>
/// Configuration for the ApplicationUser entity, defining its properties, relationships, and constraints for the database schema.
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.ToTable("Users");

        builder.HasMany<Question>()
            .WithOne()
            .HasForeignKey(q => q.AutherId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<Answer>()
            .WithOne()
            .HasForeignKey(a => a.AutherId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<Vote>()
            .WithOne()
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<UserReputation>()
            .WithOne()
            .HasForeignKey<UserReputation>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => e.UserName).IsUnique();
        builder.HasIndex(e => e.Email).IsUnique();

        builder.Property(e => e.UserName).IsRequired().HasMaxLength(256);

        builder.Property(e => e.Email).IsRequired();
    }
}
