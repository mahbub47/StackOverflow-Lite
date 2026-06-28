using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.UpdateAnswer;

public record UpdateAnswerCommand(string AnswerId, string Description) : ICommand<ErrorOr<Updated>>;