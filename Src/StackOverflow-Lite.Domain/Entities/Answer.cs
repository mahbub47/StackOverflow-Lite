using StackOverflow_Lite.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace StackOverflow_Lite.Domain.Entities;

/// <summary>
/// This class represents an answer to a question in the StackOverflow Lite application. 
/// It contains properties for the answer's description, author, associated question, posting time, 
/// and acceptance status. Additionally, it includes a collection of votes to track the upvotes 
/// and downvotes received by the answer.
/// </summary>
public class Answer
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public Guid AutherId { get; set; }
    public Guid QuestionId { get; set; }
    public DateTime PostedAt { get; set; }
    public bool IsAccepted { get; set; }

    [NotMapped]
    public int Score => Votes.Sum(v => (int)v.Type);

    public List<Vote> Votes { get; set; } = new List<Vote>();
    public Question Question { get; set; } = null!;
}
