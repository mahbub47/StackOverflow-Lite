using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Votes.Queries.GetQuestionVotes;

/// <summary>
/// Query for fetching vote count of a question
/// </summary>
/// <param name="QuestionId"></param>
public record GetQuestionVotesQuery(string QuestionId) : IQuery<ErrorOr<int>>;
