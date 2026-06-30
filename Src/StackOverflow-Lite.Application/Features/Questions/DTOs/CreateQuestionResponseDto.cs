namespace StackOverflow_Lite.Application.Features.Questions.DTOs;

/// <summary>
/// Dto or response when a Question is posted
/// </summary>
/// <param name="Id"></param>
/// <param name="Title"></param>
/// <param name="Description"></param>
/// <param name="UserId"></param>
/// <param name="PostedAt"></param>
public record CreateQuestionResponseDto(
    string Id,
    string Title,
    string Description,
    string UserId,
    DateTime PostedAt);
