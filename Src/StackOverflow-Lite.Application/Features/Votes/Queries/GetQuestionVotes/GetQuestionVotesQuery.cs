using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Votes.Queries.GetQuestionVotes;

public record GetQuestionVotesQuery(string QuestionId) : IQuery<ErrorOr<int>>;
