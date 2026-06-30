using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Auth;
using StackOverflow_Lite.Application.Features.User;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.DeleteQuestion;

/// <summary>
/// CommandHandler for deleting a question
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class DeleteQuestionCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<DeleteQuestionCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(DeleteQuestionCommand request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return UserErrors.UserNotFound;

        var question = await dbContext.Questions
                                      .Where(q => q.Id == request.QuestionId)
                                      .FirstOrDefaultAsync(cancellationToken);
        if (question is null) return QuestionErrors.QuestionNotFound;

        if (question.AutherId != user.Id) return AuthErrors.UnauthorizedError;

        //var cacheKey = $"questions:Answers:{question.Id}";

        //await cacheService.RemoveAsync(cacheKey, cancellationToken);

        dbContext.Questions.Remove(question);
        await dbContext.SaveChangesAsync();

        return new Deleted();
    }
}
