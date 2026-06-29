using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Auth;
using StackOverflow_Lite.Application.Features.Questions;
using StackOverflow_Lite.Domain.Entities;
using StackOverflow_Lite.Domain.Enums;

namespace StackOverflow_Lite.Application.Features.Votes.Commands.VoteQuestion;

public class VoteQuestionCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<VoteQuestionCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(VoteQuestionCommand request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;
        var question = await dbContext.Questions.AsNoTracking().Where(q => q.Id == Guid.Parse(request.QuestionId)).FirstOrDefaultAsync();
        if (question is null) return QuestionErrors.QuestionNotFound;
        if (question.AutherId == user.Id) return AuthErrors.UnauthorizedError;
        var vote = await dbContext.Votes.Where(v => (v.QuestionId == question.Id) && (v.UserId == user.Id))
                                        .FirstOrDefaultAsync(cancellationToken);

        if(vote is null)
        {
            var newVote = new Vote
            {
                UserId = user.Id,
                QuestionId = question.Id,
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
