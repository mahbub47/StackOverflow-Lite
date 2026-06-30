using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.Questions.DTOs;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionsByTags;

/// <summary>
/// Query for search question by tags
/// </summary>
/// <param name="Tags"></param>
public record GetQuestionByTagsQuery(List<string> Tags) : IQuery<ErrorOr<IEnumerable<QuestionDto>>>;
