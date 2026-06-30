using Dapper;
using ErrorOr;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Answers;
using System.Data;

namespace StackOverflow_Lite.Application.Features.Votes.Queries.GetAnswerVotes;

/// <summary>
/// QueryHandler for fetching vote count of an answer
/// </summary>
/// <param name="dbContext"></param>
public class GetAnswerVotesQueryHandler(ISqlConnectionFactory connectionFactory)
    : IQueryHandler<GetAnswerVotesQuery, ErrorOr<int>>
{
    public async Task<ErrorOr<int>> Handle(GetAnswerVotesQuery request, CancellationToken cancellationToken)
    {
        using IDbConnection connection = connectionFactory.CreateConnection();

        // Verify that the target answer actually exists first
        const string checkAnswerSql = "SELECT EXISTS(SELECT 1 FROM \"Answers\" WHERE \"Id\" = @AnswerId);";
        bool answerExists = await connection.ExecuteScalarAsync<bool>(checkAnswerSql, new { request.AnswerId });

        if (!answerExists)
        {
            return AnswerErrors.AnswerNotFoundError;
        }

        // Direct database-side aggregation. No rows are loaded into C# memory!
        // We use SUM(v."Type") or COUNT depending on your logic. (Based on your previous queries, 
        // score is calculated by summing vote types/values, but if you strictly need row count, use COUNT(1)).
        const string countVotesSql = @"
            SELECT CAST(COALESCE(SUM(""Type""), 0) AS INTEGER) 
            FROM ""Votes"" 
            WHERE ""AnswerId"" = @AnswerId;";

        int totalScore = await connection.ExecuteScalarAsync<int>(countVotesSql, new { request.AnswerId });

        return totalScore;
    }
}


/// below Query Handler without Dapper

//public class GetAnswerVotesQueryHandler(IApplicationDbContext dbContext) : IQueryHandler<GetAnswerVotesQuery, ErrorOr<int>>
//{
//    public async Task<ErrorOr<int>> Handle(GetAnswerVotesQuery request, CancellationToken cancellationToken)
//    {
//        var answer = await dbContext.Answers
//                                    .AsNoTracking()
//                                    .Where(a => a.Id == request.AnswerId)
//                                    .FirstOrDefaultAsync(cancellationToken);
//        if (answer is null) return AnswerErrors.AnswerNotFoundError;
//        var votes = await dbContext.Votes
//                                   .Where(v => v.AnswerId == answer.Id)
//                                   .ToListAsync(cancellationToken);
//        if (votes is null) return 0;

//        return votes.Count;
//    }
//}