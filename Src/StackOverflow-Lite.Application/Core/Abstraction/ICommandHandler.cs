using Core.Abstraction_Lite.Application.Abstraction.Core;
using MediatR;

namespace StackOverflow_Lite.Application.Core.Abstraction;

/// <summary>
/// This Interface represents the CommandHandler with response for the CQRS pattern that uses MediatR package
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}

/// <summary>
/// This interface represents the CommandHandler without a response for the CQRS pattern
/// </summary>
/// <typeparam name="TCommand"></typeparam>
public interface ICommandHandler<TCommand> : IRequestHandler<TCommand>
    where TCommand : ICommand
{ 
}
