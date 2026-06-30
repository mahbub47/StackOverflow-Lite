using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.Answers.DTOs;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.PostAnswer;

/// <summary>
/// Command for posting an answer
/// </summary>
/// <param name="QuestionId"></param>
/// <param name="Description"></param>
public record PostAnswerCommand(string QuestionId, string Description) : ICommand<ErrorOr<AnswerDto>>;
