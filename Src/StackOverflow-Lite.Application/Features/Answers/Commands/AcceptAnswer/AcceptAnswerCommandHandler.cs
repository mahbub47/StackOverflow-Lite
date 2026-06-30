using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Auth;
using StackOverflow_Lite.Application.Features.Questions;

namespace StackOverflow_Lite.Application.Features.Answers.Commands.AcceptAnswer;

/// <summary>
/// Command handler for accepting and unaccepting an answer
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class AcceptAnswerCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<AcceptAnswerCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(AcceptAnswerCommand request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;

        var question = await dbContext.Questions
                                      .AsNoTracking()
                                      .Where(q => q.Id == request.QuestionId)
                                      .FirstOrDefaultAsync(cancellationToken);
        if (question is null) return QuestionErrors.QuestionNotFound;
        if (question.AutherId != user.Id) return AuthErrors.UnauthorizedError;

        var acceptedAnswers = await dbContext.Answers
                                             .AsNoTracking()
                                             .Where(a => a.QuestionId == request.QuestionId && a.IsAccepted == true)
                                             .ToListAsync(cancellationToken);
        if (acceptedAnswers.Count > 0) return AnswerErrors.MoreThanOneAcceptedAnswerError;


        var answer = await dbContext.Answers.Where(a => a.Id == request.AnswerId)
                                            .FirstOrDefaultAsync(cancellationToken);
        if (answer is null) return AnswerErrors.AnswerNotFoundError;
        if (answer.AutherId == user.Id) return AnswerErrors.CannotAcceptOwnAnswerError;

        var answerAuther = await userService.GetUserByIdAsync(answer.AutherId.ToString());
        if(answerAuther is not null)
        {
            var answerAutherReputation = await dbContext.UserReputations
                                                        .Where(ur => ur.UserId == answerAuther.Id)
                                                        .FirstOrDefaultAsync(cancellationToken);
            if(answer.IsAccepted == true && request.IsAccepted == false)
            {
                if(answerAutherReputation?.ReputationScore > 0)
                {
                    answerAutherReputation?.ReputationScore -= 1;
                }
            }
            else if (answer.IsAccepted == false && request.IsAccepted == true)
            {
                if (answerAutherReputation?.ReputationScore >= 0)
                {
                    answerAutherReputation?.ReputationScore += 1;
                }
            }
        }
        answer.IsAccepted = request.IsAccepted;

        //var cacheKey = $"questions:Answers:{request.QuestionId}";
        //string cacheUserAnswerKey = $"user:answers:{answer.AutherId}";

        //await cacheService.RemoveAsync(cacheKey, cancellationToken);
        //await cacheService.RemoveAsync(cacheUserAnswerKey, cancellationToken);

        return new Success();
    }
}
