using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.Questions.DTOs;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetAllQuestions;

/// <summary>
/// Query for fetcting all questions from the database
/// </summary>
public record GetAllQuestionQuery() : IQuery<ErrorOr<IEnumerable<QuestionDto>>>;