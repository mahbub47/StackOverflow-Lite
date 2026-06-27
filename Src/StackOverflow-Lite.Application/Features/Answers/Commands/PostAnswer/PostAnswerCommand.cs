using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.Answers.DTOs;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.PostAnswer;

public record PostAnswerCommand(string QuestionId, string Description) : ICommand<ErrorOr<AnswerDto>>;
