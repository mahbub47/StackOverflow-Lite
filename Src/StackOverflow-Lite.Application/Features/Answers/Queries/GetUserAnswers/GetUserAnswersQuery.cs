using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.Answers.DTOs;

namespace StackOverflow_Lite.Application.Features.Answers.Queries.GetUserAnswers;

public record GetUserAnswersQuery() : IQuery<ErrorOr<IEnumerable<AnswerDto>>>;
