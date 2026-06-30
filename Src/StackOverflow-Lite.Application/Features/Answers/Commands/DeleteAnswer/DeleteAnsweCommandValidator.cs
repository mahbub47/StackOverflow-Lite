using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.DeleteAnswer;

/// <summary>
/// validation for the DeleteAnswerCommand
/// </summary>
public class DeleteAnsweCommandValidator : AbstractValidator<DeleteAnsweCommand>
{
    public DeleteAnsweCommandValidator()
    {
        RuleFor(x => x.AnswerId).NotEmpty();
    }
}
