using StackOverflow_Lite.Application.Features.Answers.DTOs;
using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Features.Questions.DTOs;

public class QuestionDetailsDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Score { get; set; } = 0;
    public UserDto User { get; set; } = null!;
    public List<string> Tags { get; set; } = new List<string>();
    public List<AnswerDto> Answers { get; set; } = new List<AnswerDto>();
}
