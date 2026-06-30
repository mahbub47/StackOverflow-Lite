using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Answers.Queries.GetQuestionAnswers;

/// <summary>
/// validator for the GetQuestionAnswerQuery
/// </summary>
public class GetQuestionAnswesQueryValidator : AbstractValidator<GetQuestionAnswesQuery>
{
    public GetQuestionAnswesQueryValidator()
    {
        RuleFor(x => x.QuestionId).NotEmpty();
    }
}
