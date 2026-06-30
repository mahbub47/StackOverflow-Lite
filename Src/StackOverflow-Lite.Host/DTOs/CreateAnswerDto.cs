namespace StackOverflow_Lite.Host.DTOs;

/// <summary>
/// DTO for accepting parameters from the user for posting an answer
/// </summary>
/// <param name="Description"></param>
public record CreateAnswerDto(string Description);
