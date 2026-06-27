using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.PostAnswer;

public class PostAnswerCommandValidator : AbstractValidator<PostAnswerCommand>
{
    public PostAnswerCommandValidator()
    {
        RuleFor(x => x.QuestionId).NotEmpty();

        RuleFor(x => x.Description).NotEmpty();
    }
}
