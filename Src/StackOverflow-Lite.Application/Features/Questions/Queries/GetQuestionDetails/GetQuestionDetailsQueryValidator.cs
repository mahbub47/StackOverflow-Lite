
using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionDetails;

/// <summary>
/// validator for the GetQuestionDetailsQuery
/// </summary>
public class GetQuestionDetailsQueryValidator : AbstractValidator<GetQuestionDetailsQuery>
{
    public GetQuestionDetailsQueryValidator()
    {
        RuleFor(x => x.QuestionId).NotEmpty();
    }
}
