namespace StackOverflow_Lite.Application.Features.Questions.DTOs;

/// <summary>
/// DTO for response questions
/// </summary>
/// <param name="Id"></param>
/// <param name="Title"></param>
/// <param name="Description"></param>
/// <param name="AutherUsername"></param>
/// <param name="Score"></param>
/// <param name="AcceptedAnswerCount"></param>
/// <param name="Tags"></param>
public record QuestionDto(
    string Id, 
    string Title, 
    string Description, 
    string AutherUsername, 
    int Score,
    int AcceptedAnswerCount,
    List<string> Tags);
