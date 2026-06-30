using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Votes.Commands.VoteAnswer;

/// <summary>
/// validator for VoteAnswerCommand
/// </summary>
public class VoteAnswerCommandValidator : AbstractValidator<VoteAnswerCommand>
{
    public VoteAnswerCommandValidator()
    {
        RuleFor(x => x.AnswerId).NotEmpty();

        RuleFor(x => x.Value).NotEmpty().Must(val => (val == 1) || (val == -1));
    }
}
