using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Answers;

namespace StackOverflow_Lite.Application.Features.Votes.Queries.GetAnswerVotes;

/// <summary>
/// QueryHandler for fetching vote count of an answer
/// </summary>
/// <param name="dbContext"></param>
public class GetAnswerVotesQueryHandler(IApplicationDbContext dbContext) : IQueryHandler<GetAnswerVotesQuery, ErrorOr<int>>
{
    public async Task<ErrorOr<int>> Handle(GetAnswerVotesQuery request, CancellationToken cancellationToken)
    {
        var answer = await dbContext.Answers
                                    .AsNoTracking()
                                    .Where(a => a.Id == request.AnswerId)
                                    .FirstOrDefaultAsync(cancellationToken);
        if (answer is null) return AnswerErrors.AnswerNotFoundError;
        var votes = await dbContext.Votes
                                   .Where(v => v.AnswerId == answer.Id)
                                   .ToListAsync(cancellationToken);
        if (votes is null) return 0;

        return votes.Count;
    }
}