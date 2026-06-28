using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Answers.Queries.GetQuestionAnswers;

public class GetQuestionAnswesQueryValidator : AbstractValidator<GetQuestionAnswesQuery>
{
    public GetQuestionAnswesQueryValidator()
    {
        RuleFor(x => x.QuestionId).NotEmpty();
    }
}
