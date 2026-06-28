namespace StackOverflow_Lite.Application.Features.Questions.DTOs;

public record QuestionDto(
    string Id, 
    string Title, 
    string Description, 
    string AutherUsername, 
    int Score,
    int AcceptedAnswerCount,
    List<string> Tags);
