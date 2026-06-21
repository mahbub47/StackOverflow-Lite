namespace StackOverflow_Lite.Domain.Entities;

/// <summary>
/// This class represents the many-to-many relationship between questions and tags in the StackOverflow Lite application.
/// </summary>
public class QuestionTag
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public Guid TagId { get; set; }

    public Question Question { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}
