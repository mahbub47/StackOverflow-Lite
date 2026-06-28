using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Auth;
using StackOverflow_Lite.Application.Features.Questions;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.AcceptAnswer;

public class AcceptAnswerCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<AcceptAnswerCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(AcceptAnswerCommand request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;
        var question = await dbContext.Questions.AsNoTracking()
                                                .Where(q => q.Id == Guid.Parse(request.QuestionId))
                                                .FirstOrDefaultAsync(cancellationToken);
        if (question is null) return QuestionErrors.QuestionNotFound;
        if (question.AutherId != user.Id) return AuthErrors.UnauthorizedError;
        var answer = await dbContext.Answers.Where(a => a.Id == Guid.Parse(request.AnswerId))
                                            .FirstOrDefaultAsync(cancellationToken);
        if (answer is null) return AnswerErrors.AnswerNotFoundError;
        answer.IsAccepted = request.IsAccepted;

        return new Success();
    }
}
