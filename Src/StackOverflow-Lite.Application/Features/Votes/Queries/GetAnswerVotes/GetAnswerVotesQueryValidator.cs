using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Votes.Queries.GetAnswerVotes;

/// <summary>
/// validator for GetAnswerVoteQuery
/// </summary>
public class GetAnswerVotesQueryValidator : AbstractValidator<GetAnswerVotesQuery>
{
    public GetAnswerVotesQueryValidator()
    {
        RuleFor(x => x.AnswerId).NotEmpty();
    }
}
