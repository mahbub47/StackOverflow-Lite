
using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionDetails;

public class GetQuestionDetailsQueryValidator : AbstractValidator<GetQuestionDetailsQuery>
{
    public GetQuestionDetailsQueryValidator()
    {
        RuleFor(x => x.QuestionId).NotEmpty();
    }
}
