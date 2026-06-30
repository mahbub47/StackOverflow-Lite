using MediatR;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using System.Windows.Input;

namespace StackOverflow_Lite.Application.Core.Behaviors;

/// <summary>
/// This PipelineBehavior class handles transactional operations for the commands that inherit ITransactionalCommand
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IApplicationDbContext _context;

    public TransactionBehavior(IApplicationDbContext context) => _context = context;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if(request is not ITransactionalCommand) return await next();

        try
        {
            await _context.BeginTransactionAsync(cancellationToken);

            var response = await next();

            await _context.CommitTransactionAsync(cancellationToken);

            return response;
        }
        catch
        {
            await _context.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
