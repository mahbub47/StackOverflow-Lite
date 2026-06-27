using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Features.Answers.DTOs;

public class AnswerDto
{
    public string Id { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsAccepted { get; set; }
    public UserDto User { get; set; } = null!;
    public DateTime PostedAt { get; set; }
    public int Score { get; set; }
}
