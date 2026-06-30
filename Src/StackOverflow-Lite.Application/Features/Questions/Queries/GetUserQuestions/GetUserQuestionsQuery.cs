using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.Questions.DTOs;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetUserQuestions;

/// <summary>
/// Query for questions posted by the logged in user
/// </summary>
public record GetUserQuestionsQuery() : IQuery<ErrorOr<IEnumerable<QuestionDto>>>;
