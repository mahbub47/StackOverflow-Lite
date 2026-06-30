using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StackOverflow_Lite.Domain.Entities;

namespace StackOverflow_Lite.Infrastructure.Persistance.Configuration;

/// <summary>
/// Configuration for the Answer entity, defining its properties, relationships, and constraints for the database schema.
/// </summary>
public class AnswerConfiguration : IEntityTypeConfiguration<Answer>
{
    public void Configure(EntityTypeBuilder<Answer> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Description)
            .IsRequired()
            .HasMaxLength(5000);

        builder.Property(a => a.AutherId)
            .IsRequired();

        builder.Property(a => a.QuestionId).IsRequired();
        
        builder.HasMany(a => a.Votes)
            .WithOne(v => v.Answer)
            .HasForeignKey(v => v.AnswerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
