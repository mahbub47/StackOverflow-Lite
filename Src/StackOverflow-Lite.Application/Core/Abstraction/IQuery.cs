using MediatR;

namespace Core.Abstraction_Lite.Application.Abstraction.Core;

public interface IQuery<TResponse> : IRequest<TResponse>
{
}
