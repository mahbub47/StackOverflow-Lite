namespace StackOverflow_Lite.Domain.Entities;

public class UserReputation
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int Upvotes { get; set; }
    public int Downvotes { get; set; }
    public int ReputationScore { get; set; }
}
