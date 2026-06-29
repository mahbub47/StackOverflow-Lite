using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Answers;

public static class AnswerErrors
{
    public static Error AnswerNotFoundError => Error.NotFound("Answer.NotFound", "Answer not found");
    public static Error MoreThanOneAcceptedAnswerError => Error.Forbidden("Answer.MoreThanOneAcceptedAnswerError", "Cannot accept more than one answers");
    public static Error CannotAcceptOwnAnswerError => Error.Forbidden("Answer.CannotAcceptOwnAnswer", "Cannot accept own answer");

}
