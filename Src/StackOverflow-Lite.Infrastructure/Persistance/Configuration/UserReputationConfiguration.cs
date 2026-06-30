using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StackOverflow_Lite.Domain.Entities;

namespace StackOverflow_Lite.Infrastructure.Persistance.Configuration;

/// <summary>
/// Entity Configuration for UserReputation Entity
/// </summary>
public class UserReputationConfiguration : IEntityTypeConfiguration<UserReputation>
{
    public void Configure(EntityTypeBuilder<UserReputation> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReputationScore).HasDefaultValue(0);
        builder.Property(x => x.Upvotes).HasDefaultValue(0);
        builder.Property(x => x.Downvotes).HasDefaultValue(0);
    }
}
