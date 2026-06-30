namespace StackOverflow_Lite.Domain.Entities;

/// <summary>
/// This class represents a tag in the StackOverflow Lite application.
/// </summary>
public class Tag
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<QuestionTag> QuestionTags { get; set; } = new List<QuestionTag>();
}
