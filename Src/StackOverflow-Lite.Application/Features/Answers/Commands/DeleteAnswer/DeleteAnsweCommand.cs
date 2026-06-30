using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.DeleteAnswer;

/// <summary>
/// Command for Deleting and answer by the auther
/// </summary>
/// <param name="AnswerId"></param>
public record DeleteAnsweCommand(Guid AnswerId) : ICommand<ErrorOr<Deleted>>;
