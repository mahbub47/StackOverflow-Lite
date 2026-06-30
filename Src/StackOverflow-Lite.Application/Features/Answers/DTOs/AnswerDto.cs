using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Features.Answers.DTOs;

/// <summary>
/// DTO for returning response for Answer
/// </summary>
public record AnswerDto(
    string Id,
    string Content,
    bool IsAccepted,
    UserDto User,
    DateTime PostedAt,
    int Score
);
