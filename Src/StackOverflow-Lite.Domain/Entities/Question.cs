using System.ComponentModel.DataAnnotations.Schema;

namespace StackOverflow_Lite.Domain.Entities;

/// <summary>
/// This class represents a question in the StackOverflow Lite application. 
/// It contains properties for the question's title, description, author, 
/// posting time, and associated answers. Additionally, it includes collections for tags and 
/// votes to track the question's categorization and popularity. The class also provides computed 
/// properties to easily access accepted answers and vote counts.
/// </summary>
public class Question
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid AutherId { get; set; }
    public DateTime PostedAt { get; set; }
    public int Score => Votes.Sum(v => (int)v.Type);

    [NotMapped]
    public List<Answer> AcceptedAnswers => Answers.Where(a => a.IsAccepted == true).ToList();

    public List<Answer> Answers { get; set; } = new List<Answer>();
    public List<QuestionTag> QuestionTags { get; set; } = new List<QuestionTag>();
    public List<Vote> Votes { get; set; } = new List<Vote>();
}
