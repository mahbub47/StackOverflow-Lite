using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.PostQuestion;

public class PostQuestionCommandValidator : AbstractValidator<PostQuestionCommand>
{
    public PostQuestionCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty();

        RuleFor(x => x.Description).NotEmpty();
    }
}
