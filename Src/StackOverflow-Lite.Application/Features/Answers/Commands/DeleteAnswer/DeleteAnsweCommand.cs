using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.DeleteAnswer;

public record DeleteAnsweCommand(string AnswerId) : ICommand<ErrorOr<Deleted>>;
