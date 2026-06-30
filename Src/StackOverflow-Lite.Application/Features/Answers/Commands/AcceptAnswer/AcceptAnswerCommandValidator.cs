using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.AcceptAnswer;

/// <summary>
/// Fluent validation logic for AcceptAnswerCommand
/// </summary>
public class AcceptAnswerCommandValidator : AbstractValidator<AcceptAnswerCommand>
{
    public AcceptAnswerCommandValidator()
    {
        RuleFor(x => x.QuestionId).NotEmpty();

        RuleFor(x => x.AnswerId).NotEmpty();

        RuleFor(x => x.IsAccepted).NotEmpty();
    }
}
