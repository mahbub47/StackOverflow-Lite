using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Votes.Commands.VoteQuestion;

public class VoteQuestionCommandValidator : AbstractValidator<VoteQuestionCommand>
{
    public VoteQuestionCommandValidator()
    {
        RuleFor(x => x.QuestionId).NotEmpty();

        RuleFor(x => x.Value).NotEmpty().Must(val => (val == 1) || (val == -1));
    }
}
