using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.Questions.DTOs;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionDetails;

public record GetQuestionDetailsQuery(string QuestionId) : IQuery<ErrorOr<QuestionDetailsDto>>;
