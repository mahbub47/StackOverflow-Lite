using MediatR;

namespace Core.Abstraction_Lite.Application.Abstraction.Core;

/// <summary>
/// This interface represents the Command for the CQRS that inherits IRequest<TResponse> from the MediatR package
/// </summary>
/// <typeparam name="TResponse"></typeparam>
public interface ICommand<TResponse> : IRequest<TResponse> { }

/// <summary>
/// This interface represents the Command without a response for the CQRS pattern
/// </summary>
public interface ICommand : IRequest { }
