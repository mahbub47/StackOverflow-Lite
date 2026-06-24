using Core.Abstraction_Lite.Application.Abstraction.Core;
using MediatR;

namespace StackOverflow_Lite.Application.Core.Abstraction;

public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}

public interface ICommandHandler<TCommand> : IRequestHandler<TCommand>
    where TCommand : ICommand
{ 
}
