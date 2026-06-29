using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Votes.Queries.GetAnswerVotes;

public record GetAnswerVotesQuery(string AnswerId) : IQuery<ErrorOr<int>>;
