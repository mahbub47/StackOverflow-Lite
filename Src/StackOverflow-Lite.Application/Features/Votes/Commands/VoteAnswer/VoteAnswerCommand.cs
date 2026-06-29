using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Votes.Commands.VoteAnswer;

public record VoteAnswerCommand(string AnswerId, int Value) : ICommand<ErrorOr<Success>>;
