using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Auth;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.UpdateAnswer;

/// <summary>
/// CommandHandler for updaing an answer
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class UpdateAnswerCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<UpdateAnswerCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(UpdateAnswerCommand request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;

        var answer = await dbContext.Answers
                                    .Where(a => a.Id == request.AnswerId)
                                    .FirstOrDefaultAsync(cancellationToken);
        if (answer is null) return AnswerErrors.AnswerNotFoundError;
        if (answer.AutherId != user.Id) return AuthErrors.UnauthorizedError;
        answer.Description = request.Description;

        //var cacheKey = $"questions:Answers:{answer.QuestionId}";
        //string cacheUserAnswerKey = $"user:answers:{user.Id}";

        //await cacheService.RemoveAsync(cacheKey, cancellationToken);
        //await cacheService.RemoveAsync(cacheUserAnswerKey, cancellationToken);

        await dbContext.SaveChangesAsync();

        return new Updated();
    }
}
