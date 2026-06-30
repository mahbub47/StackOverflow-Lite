using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Votes.Queries.GetAnswerVotes;

/// <summary>
/// Query for fetching vote count for an answer
/// </summary>
/// <param name="AnswerId"></param>
public record GetAnswerVotesQuery(string AnswerId) : IQuery<ErrorOr<int>>;
