using Core.Abstraction_Lite.Application.Abstraction.Core;
using MediatR;

namespace StackOverflow_Lite.Application.Core.Abstraction;

public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
}
