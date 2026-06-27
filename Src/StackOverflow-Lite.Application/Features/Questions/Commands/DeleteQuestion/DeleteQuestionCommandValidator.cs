using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.DeleteQuestion;

public class DeleteQuestionCommandValidator : AbstractValidator<DeleteQuestionCommand>
{
    public DeleteQuestionCommandValidator()
    {
        RuleFor(x => x.questionId).NotEmpty();
    }
}
