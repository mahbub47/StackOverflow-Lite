using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Votes.Queries.GetAnswerVotes;

public class GetAnswerVotesQueryValidator : AbstractValidator<GetAnswerVotesQuery>
{
    public GetAnswerVotesQueryValidator()
    {
        RuleFor(x => x.AnswerId).NotEmpty();
    }
}
