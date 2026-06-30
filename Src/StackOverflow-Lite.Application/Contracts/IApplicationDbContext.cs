using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Domain.Entities;

namespace StackOverflow_Lite.Application.Contracts;

/// <summary>
/// This interface represents the contract between application layer to EF Core DbContext
/// </summary>
public interface IApplicationDbContext
{
    public DbSet<Question> Questions { get; set; }
    public DbSet<Answer> Answers { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<QuestionTag> QuestionTags { get; set; }
    public DbSet<Vote> Votes { get; set; }
    public DbSet<UserReputation> UserReputations { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
