namespace StackOverflow_Lite.Domain.Entities;

/// <summary>
/// This Entity contains information about a user reeputation
/// </summary>
public class UserReputation
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int Upvotes { get; set; }
    public int Downvotes { get; set; }
    public int ReputationScore { get; set; }
}
