using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Questions;

/// <summary>
/// Custom errors for Question
/// </summary>
public static class QuestionErrors
{
    public static Error QuestionCreationFailed => Error.Failure("Question.QuestionCreationFailed", "Question creation failed to some reason");
    public static Error QuestionNotFound => Error.NotFound("Question.QuestionNotFound", "Question not found");
}
