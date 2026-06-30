using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Core.Abstraction;

namespace StackOverflow_Lite.Application.Features.Votes.Commands.VoteAnswer;

/// <summary>
/// Command for voting an answer
/// </summary>
/// <param name="AnswerId"></param>
/// <param name="Value"></param>
public record VoteAnswerCommand(
    string AnswerId, 
    int Value) : ICommand<ErrorOr<Success>>, ITransactionalCommand;
