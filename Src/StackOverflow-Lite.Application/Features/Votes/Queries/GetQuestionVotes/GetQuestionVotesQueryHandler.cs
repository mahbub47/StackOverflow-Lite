using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions;

namespace StackOverflow_Lite.Application.Features.Votes.Queries.GetQuestionVotes;

/// <summary>
/// QueryHandler for fetching vote count of a question
/// </summary>
/// <param name="dbContext"></param>
public class GetQuestionVotesQueryHandler(IApplicationDbContext dbContext) : IQueryHandler<GetQuestionVotesQuery, ErrorOr<int>>
{
    public async Task<ErrorOr<int>> Handle(GetQuestionVotesQuery request, CancellationToken cancellationToken)
    {
        var question = await dbContext.Questions
                                      .AsNoTracking()
                                      .Where(q => q.Id == request.QuestionId)
                                      .FirstOrDefaultAsync(cancellationToken);
        if (question is null) return QuestionErrors.QuestionNotFound;
        var votes = await dbContext.Votes
                                   .Where(v => v.QuestionId == question.Id)
                                   .ToListAsync(cancellationToken);
        if (votes is null) return 0;

        return votes.Count;
    }
}
