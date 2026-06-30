namespace StackOverflow_Lite.Host.DTOs;

/// <summary>
/// DTO for accepting or reiciving perameters from user for updating a question
/// </summary>
/// <param name="Title"></param>
/// <param name="Description"></param>
public record UpdateQuestionDto(string Title, string Description);
