using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.Answers.DTOs;

namespace StackOverflow_Lite.Application.Features.Answers.Queries.GetQuestionAnswers;

public record GetQuestionAnswesQuery(string QuestionId) : IQuery<ErrorOr<IEnumerable<AnswerDto>>>;
