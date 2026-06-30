using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.UpdateQuestion;

/// <summary>
/// Validator for UpdateQuestionCommand
/// </summary>
public class UpdateQuestionCommandValidator : AbstractValidator<UpdateQuestionCommand>
{
    public UpdateQuestionCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty();

        RuleFor(x => x.Description).NotEmpty();
    }
}
