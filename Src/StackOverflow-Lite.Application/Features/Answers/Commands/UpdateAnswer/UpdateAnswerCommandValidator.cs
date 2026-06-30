using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.UpdateAnswer;

/// <summary>
/// validation for the UpdateAnswerCommand
/// </summary>
public class UpdateAnswerCommandValidator  : AbstractValidator<UpdateAnswerCommand>
{
    public UpdateAnswerCommandValidator()
    {
        RuleFor(x => x.AnswerId).NotEmpty();
    }
}
