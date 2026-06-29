using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Answers;
using StackOverflow_Lite.Application.Features.Auth;
using StackOverflow_Lite.Domain.Entities;
using StackOverflow_Lite.Domain.Enums;

namespace StackOverflow_Lite.Application.Features.Votes.Commands.VoteAnswer;

public class VoteAnswerCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<VoteAnswerCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(VoteAnswerCommand request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;

        var answer = await dbContext.Answers.AsNoTracking()
                                            .Where(a => a.Id == Guid.Parse(request.AnswerId))
                                            .FirstOrDefaultAsync(cancellationToken);

        if (answer is null) return AnswerErrors.AnswerNotFoundError;
        if (answer.AutherId == user.Id) return AuthErrors.UnauthorizedError;

        var vote = await dbContext.Votes.Where(v => (v.AnswerId == answer.Id) && (v.UserId == user.Id))
                                        .FirstOrDefaultAsync (cancellationToken);

        if(vote is null)
        {
            var newVote = new Vote
            {
                UserId = user.Id,
                AnswerId = answer.Id,
                Type = request.Value == 1 ? VoteType.Upvote : VoteType.Downvote,
            };

            await dbContext.Votes.AddAsync(newVote);
        }
        else
        {
            if((vote.Type == VoteType.Upvote && request.Value == 1) || (vote.Type == VoteType.Downvote && request.Value == -1))
            {
                dbContext.Votes.Remove(vote);
            }
            else
            {
                vote.Type = request.Value == 1 ? VoteType.Upvote : VoteType.Downvote; 
            }
        }

        await dbContext.SaveChangesAsync();
        return new Success();
    }
}
