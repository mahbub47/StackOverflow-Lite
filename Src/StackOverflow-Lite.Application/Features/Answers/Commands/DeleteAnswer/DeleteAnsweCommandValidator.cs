using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.DeleteAnswer;

public class DeleteAnsweCommandValidator : AbstractValidator<DeleteAnsweCommand>
{
    public DeleteAnsweCommandValidator()
    {
        RuleFor(x => x.AnswerId).NotEmpty();
    }
}
