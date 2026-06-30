using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.DeleteQuestion;

/// <summary>
/// Validator for the deleting question command
/// </summary>
public class DeleteQuestionCommandValidator : AbstractValidator<DeleteQuestionCommand>
{
    public DeleteQuestionCommandValidator()
    {
        RuleFor(x => x.questionId).NotEmpty();
    }
}
