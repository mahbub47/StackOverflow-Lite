using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Votes.Queries.GetQuestionVotes;

/// <summary>
/// validator for GetQuestionVotesQuery
/// </summary>
public class GetQuestionVotesQueryValidator : AbstractValidator<GetQuestionVotesQuery>
{
    public GetQuestionVotesQueryValidator()
    {
        RuleFor(x => x.QuestionId).NotEmpty();
    }
}
