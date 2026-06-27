namespace StackOverflow_Lite.Application.Features.Questions.DTOs;

public record CreateQuestionResponseDto(
    string Id,
    string Title,
    string Description,
    string UserId,
    DateTime PostedAt);
