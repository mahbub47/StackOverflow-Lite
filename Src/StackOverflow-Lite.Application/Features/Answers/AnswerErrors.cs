using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Answers;

public static class AnswerErrors
{
    public static Error AnswerNotFoundError => Error.NotFound("Answer.NotFound", "Answer not found");
}
