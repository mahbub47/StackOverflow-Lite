using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.Questions.DTOs;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionDetails;

/// <summary>
/// Query for fetching details of a specific question
/// </summary>
/// <param name="QuestionId"></param>
public record GetQuestionDetailsQuery(string QuestionId) : IQuery<ErrorOr<QuestionDto>>;
