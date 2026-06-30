using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.UpdateAnswer;

/// <summary>
/// Command for updating an answer by the auther
/// </summary>
/// <param name="AnswerId"></param>
/// <param name="Description"></param>
public record UpdateAnswerCommand(string AnswerId, string Description) : ICommand<ErrorOr<Updated>>;