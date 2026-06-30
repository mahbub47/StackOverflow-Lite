using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.Answers.DTOs;

namespace StackOverflow_Lite.Application.Features.Answers.Queries.GetUserAnswers;

/// <summary>
/// Query for fetching all the answers posted by logged in user
/// </summary>
public record GetUserAnswersQuery() : IQuery<ErrorOr<IEnumerable<AnswerDto>>>;
