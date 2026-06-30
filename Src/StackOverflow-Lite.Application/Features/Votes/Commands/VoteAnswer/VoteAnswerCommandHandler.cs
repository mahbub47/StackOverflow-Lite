using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Answers;
using StackOverflow_Lite.Application.Features.Auth;
using StackOverflow_Lite.Domain.Entities;
using StackOverflow_Lite.Domain.Enums;

namespace StackOverflow_Lite.Application.Features.Votes.Commands.VoteAnswer;

/// <summary>
/// CommandHandler for voting an answer
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class VoteAnswerCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<VoteAnswerCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(VoteAnswerCommand request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;

        var answer = await dbContext.Answers
                                    .AsNoTracking()
                                    .Where(a => a.Id == request.AnswerId)
                                    .FirstOrDefaultAsync(cancellationToken);

        if (answer is null) return AnswerErrors.AnswerNotFoundError;
        if (answer.AutherId == user.Id) return AuthErrors.UnauthorizedError;

        var vote = await dbContext.Votes
                                  .Where(v => (v.AnswerId == answer.Id) && (v.UserId == user.Id))
                                  .FirstOrDefaultAsync (cancellationToken);

        var answerAuther = await userService.GetUserByIdAsync(answer.AutherId.ToString());
        var answerAutherReputation = await dbContext.UserReputations
                                                    .Where(ur => ur.UserId == answerAuther.Id)
                                                    .FirstAsync(cancellationToken);

        if(vote is null)
        {
            var newVote = new Vote
            {
                UserId = user.Id,
                AnswerId = answer.Id,
                Type = request.Value == 1 ? VoteType.Upvote : VoteType.Downvote,
            };

            if(newVote.Type == VoteType.Upvote)
            {
                answerAutherReputation.Upvotes += 1;
                answerAutherReputation.ReputationScore += 1;
            }
            else
            {
                answerAutherReputation.Downvotes += 1;
                if (answerAutherReputation.ReputationScore > 0)
                {
                    answerAutherReputation.ReputationScore -= 1;
                }
            }

            await dbContext.Votes.AddAsync(newVote);
        }
        else
        {
            if((vote.Type == VoteType.Upvote && request.Value == 1) || (vote.Type == VoteType.Downvote && request.Value == -1))
            {
                if (vote.Type == VoteType.Upvote)
                {
                    if(answerAutherReputation.Upvotes > 0)
                    {
                        answerAutherReputation.Upvotes -= 1;
                    }
                    if (answerAutherReputation.ReputationScore > 0)
                    {
                        answerAutherReputation.ReputationScore -= 1;
                    }
                }
                else
                {
                    if (answerAutherReputation.Downvotes > 0)
                    {
                        answerAutherReputation.Downvotes -= 1;
                    }
                    answerAutherReputation.ReputationScore += 1;
                }
                dbContext.Votes.Remove(vote);
            }
            else
            {
                vote.Type = request.Value == 1 ? VoteType.Upvote : VoteType.Downvote;
                if (vote.Type == VoteType.Upvote)
                {
                    answerAutherReputation.Upvotes += 1;
                    answerAutherReputation.ReputationScore += 1;
                }
                else
                {
                    answerAutherReputation.Downvotes += 1;
                    if (answerAutherReputation.ReputationScore > 0)
                    {
                        answerAutherReputation.ReputationScore -= 1;
                    }
                }
            }
        }

        return new Success();
    }
}
