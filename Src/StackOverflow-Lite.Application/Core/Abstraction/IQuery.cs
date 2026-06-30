using MediatR;

namespace Core.Abstraction_Lite.Application.Abstraction.Core;

/// <summary>
/// This interface represents the Query for the CQRS pattern
/// </summary>
/// <typeparam name="TResponse"></typeparam>
public interface IQuery<TResponse> : IRequest<TResponse>
{
}
