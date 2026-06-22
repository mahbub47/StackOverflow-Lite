using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StackOverflow_Lite.Domain.Entities;

namespace StackOverflow_Lite.Infrastructure.Persistance.Configuration;

/// <summary>
/// Configures the Vote entity for Entity Framework Core by setting the primary key, requiring UserId, and adding a
/// check constraint that ensures exactly one of QuestionId or AnswerId is non-null.
/// </summary>
/// <remarks>Applied during model building via ModelBuilder.ApplyConfiguration. Adds a table-level check
/// constraint named CK_Vote_QuestionOrAnswer to enforce that either QuestionId or AnswerId is populated, but not
/// both.</remarks>
public class VoteConfiguration : IEntityTypeConfiguration<Vote>
{
    public void Configure(EntityTypeBuilder<Vote> builder)
    {
        builder.HasKey(v => v.Id);

        builder.Property(v => v.UserId)
            .IsRequired();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Vote_QuestionOrAnswer", 
                @"(
                    (""QuestionId"" IS NOT NULL AND ""AnswerId"" IS NULL)
                    OR
                    (""QuestionId"" IS NULL AND ""AnswerId"" IS NOT NULL)
                 )");
        });
    }
}
