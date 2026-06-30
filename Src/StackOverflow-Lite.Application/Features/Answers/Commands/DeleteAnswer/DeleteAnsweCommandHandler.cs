using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Auth;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.DeleteAnswer;

/// <summary>
/// Command handler for deleting an answer
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class DeleteAnsweCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<DeleteAnsweCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(DeleteAnsweCommand request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;

        var answer = await dbContext.Answers
                                    .Where(a => a.Id == request.AnswerId)
                                    .FirstOrDefaultAsync(cancellationToken);
        if (answer is null) return AnswerErrors.AnswerNotFoundError;
        if (answer.AutherId != user.Id) return AuthErrors.UnauthorizedError;

        //var cacheKey = $"questions:Answers:{answer.QuestionId}";
        //string cacheUserAnswerKey = $"user:answers:{user.Id}";

        //await cacheService.RemoveAsync(cacheKey, cancellationToken);
        //await cacheService.RemoveAsync(cacheUserAnswerKey, cancellationToken);

        dbContext.Answers.Remove(answer);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new Deleted();
    }
}
