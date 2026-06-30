using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.User;

namespace StackOverflow_Lite.Application.Features.Questions.Commands.UpdateQuestion;


/// <summary>
/// CommandHandler for updating a question
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class UpdateQuestionCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<UpdateQuestionCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(UpdateQuestionCommand request, CancellationToken cancellationToken)
    {
        var questionId = Guid.TryParse(request.QuestionId, out var result) ? result : Guid.Empty;
        var question = await dbContext.Questions
                                      .Where(q => q.Id == questionId)
                                      .FirstOrDefaultAsync(cancellationToken);
        if (question is null) return QuestionErrors.QuestionNotFound;

        var user = await userService.GetloginUserAsync();
        if (user is null) return UserErrors.UserNotFound;
        if (question.AutherId != user.Id) return UserErrors.UserNotFound;

        question.Title = request.Title;
        question.Description = request.Description;

        await dbContext.SaveChangesAsync(cancellationToken);

        return new Updated();
    }
}
