using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.PostQuestion;

/// <summary>
/// Validator for the PostQuestionCommand
/// </summary>
public class PostQuestionCommandValidator : AbstractValidator<PostQuestionCommand>
{
    public PostQuestionCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty();

        RuleFor(x => x.Description).NotEmpty();
    }
}
