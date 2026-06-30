using Core.Abstraction_Lite.Application.Abstraction.Core;
using MediatR;

namespace StackOverflow_Lite.Application.Core.Abstraction;

/// <summary>
/// This interface represents the QueryHandler for the CQRS pattern
/// </summary>
/// <typeparam name="TQuery"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
}
