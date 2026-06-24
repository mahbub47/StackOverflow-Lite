using MediatR;

namespace Core.Abstraction_Lite.Application.Abstraction.Core;

public interface ICommand<TResponse> : IRequest<TResponse> { }

public interface ICommand : IRequest { }
