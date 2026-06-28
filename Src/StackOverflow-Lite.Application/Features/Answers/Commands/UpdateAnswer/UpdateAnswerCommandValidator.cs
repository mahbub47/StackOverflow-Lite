using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.UpdateAnswer;

public class UpdateAnswerCommandValidator  : AbstractValidator<UpdateAnswerCommand>
{
    public UpdateAnswerCommandValidator()
    {
        RuleFor(x => x.AnswerId).NotEmpty();
    }
}
