using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.Questions.DTOs;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetAllQuestions;

public record GetAllQuestionQuery() : IQuery<ErrorOr<ICollection<QuestionDto>>>;