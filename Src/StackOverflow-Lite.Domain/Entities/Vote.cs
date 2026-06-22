using StackOverflow_Lite.Domain.Enums;

namespace StackOverflow_Lite.Domain.Entities;

/// <summary>
/// This class represents a vote in the StackOverflow Lite application. It contains properties for the user who cast the vote,
/// </summary>
public class Vote
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? QuestionId { get; set; }
    public Guid? AnswerId { get; set; }
    public VoteType Type { get; set; }

    public Question? Question { get; set; } = null;
    public Answer? Answer { get; set; } = null;
}
