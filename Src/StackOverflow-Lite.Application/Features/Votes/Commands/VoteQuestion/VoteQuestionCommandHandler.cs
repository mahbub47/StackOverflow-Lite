using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Auth;
using StackOverflow_Lite.Application.Features.Questions;
using StackOverflow_Lite.Domain.Entities;
using StackOverflow_Lite.Domain.Enums;

namespace StackOverflow_Lite.Application.Features.Votes.Commands.VoteQuestion;

/// <summary>
/// CommandHandler for voting a question
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class VoteQuestionCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<VoteQuestionCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(VoteQuestionCommand request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;

        var question = await dbContext.Questions
                                      .AsNoTracking()
                                      .Where(q => q.Id == request.QuestionId)
                                      .FirstOrDefaultAsync(cancellationToken);
        if (question is null) return QuestionErrors.QuestionNotFound;
        if (question.AutherId == user.Id) return AuthErrors.UnauthorizedError;

        var vote = await dbContext.Votes
                                  .Where(v => (v.QuestionId == question.Id) && (v.UserId == user.Id))
                                  .FirstOrDefaultAsync(cancellationToken);

        var questionAuther = await userService.GetUserByIdAsync(question.AutherId.ToString());
        var questionAutherReputation = await dbContext.UserReputations
                                                      .Where(ur => ur.UserId == questionAuther.Id)
                                                      .FirstAsync(cancellationToken);

        if(vote is null)
        {
            var newVote = new Vote
            {
                UserId = user.Id,
                QuestionId = question.Id,
                Type = request.Value == 1 ? VoteType.Upvote : VoteType.Downvote,
            };

            if (newVote.Type == VoteType.Upvote)
            {
                questionAutherReputation.Upvotes += 1;
                questionAutherReputation.ReputationScore += 1;
            }
            else
            {
                questionAutherReputation.Downvotes += 1;
                if (questionAutherReputation.ReputationScore > 0)
                {
                    questionAutherReputation.ReputationScore -= 1;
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
                    if (questionAutherReputation.Upvotes > 0)
                    {
                        questionAutherReputation.Upvotes -= 1;
                    }
                    if (questionAutherReputation.ReputationScore > 0)
                    {
                        questionAutherReputation.ReputationScore -= 1;
                    }
                }
                else
                {
                    if (questionAutherReputation.Downvotes > 0)
                    {
                        questionAutherReputation.Downvotes -= 1;
                    }
                    questionAutherReputation.ReputationScore += 1;
                }
                dbContext.Votes.Remove(vote);
            }
            else
            {
                vote.Type = request.Value == 1 ? VoteType.Upvote : VoteType.Downvote;
                if (vote.Type == VoteType.Upvote)
                {
                    questionAutherReputation.Upvotes += 1;
                    questionAutherReputation.ReputationScore += 1;
                }
                else
                {
                    questionAutherReputation.Downvotes += 1;
                    if (questionAutherReputation.ReputationScore > 0)
                    {
                        questionAutherReputation.ReputationScore -= 1;
                    }
                }
            }
        }

        return new Success();
    }
}
