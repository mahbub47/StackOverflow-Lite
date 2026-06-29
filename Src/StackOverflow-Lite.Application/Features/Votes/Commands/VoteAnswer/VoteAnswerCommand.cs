using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Core.Abstraction;

namespace StackOverflow_Lite.Application.Features.Votes.Commands.VoteAnswer;

public record VoteAnswerCommand(
    string AnswerId, 
    int Value) : ICommand<ErrorOr<Success>>, ITransactionalCommand;
