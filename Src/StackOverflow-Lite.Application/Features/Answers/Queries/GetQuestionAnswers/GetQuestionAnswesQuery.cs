using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.Answers.DTOs;

namespace StackOverflow_Lite.Application.Features.Answers.Queries.GetQuestionAnswers;

/// <summary>
/// Query for fetching all answers of a specific question from the database
/// </summary>
/// <param name="QuestionId"></param>
public record GetQuestionAnswesQuery(string QuestionId) : IQuery<ErrorOr<IEnumerable<AnswerDto>>>;
