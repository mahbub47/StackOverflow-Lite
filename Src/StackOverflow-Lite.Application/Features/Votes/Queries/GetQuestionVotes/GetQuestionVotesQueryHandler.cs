using Dapper;
using ErrorOr;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions;
using System.Data;

namespace StackOverflow_Lite.Application.Features.Votes.Queries.GetQuestionVotes;

/// <summary>
/// QueryHandler for fetching vote count of a question
/// </summary>
/// <param name="dbContext"></param>
public class GetQuestionVotesQueryHandler(ISqlConnectionFactory connectionFactory)
    : IQueryHandler<GetQuestionVotesQuery, ErrorOr<int>>
{
    public async Task<ErrorOr<int>> Handle(GetQuestionVotesQuery request, CancellationToken cancellationToken)
    {
        using IDbConnection connection = connectionFactory.CreateConnection();

        // Instantly verify if the parent question exists via a lightweight lookup
        const string checkQuestionSql = "SELECT EXISTS(SELECT 1 FROM \"Questions\" WHERE \"Id\" = @QuestionId);";
        bool questionExists = await connection.ExecuteScalarAsync<bool>(checkQuestionSql, new { request.QuestionId });

        if (!questionExists)
        {
            return QuestionErrors.QuestionNotFound;
        }

        // Perform the mathematical summation directly inside the database engine.
        // If your business rule requires raw vote row count instead of score weights, swap SUM("Type") to COUNT(1).
        const string countVotesSql = @"
            SELECT CAST(COALESCE(SUM(""Type""), 0) AS INTEGER) 
            FROM ""Votes"" 
            WHERE ""QuestionId"" = @QuestionId;";

        int totalScore = await connection.ExecuteScalarAsync<int>(countVotesSql, new { request.QuestionId });

        return totalScore;
    }
}

/// below query handler without Dapper

//public class GetQuestionVotesQueryHandler(IApplicationDbContext dbContext) : IQueryHandler<GetQuestionVotesQuery, ErrorOr<int>>
//{
//    public async Task<ErrorOr<int>> Handle(GetQuestionVotesQuery request, CancellationToken cancellationToken)
//    {
//        var question = await dbContext.Questions
//                                      .AsNoTracking()
//                                      .Where(q => q.Id == request.QuestionId)
//                                      .FirstOrDefaultAsync(cancellationToken);
//        if (question is null) return QuestionErrors.QuestionNotFound;
//        var votes = await dbContext.Votes
//                                   .Where(v => v.QuestionId == question.Id)
//                                   .ToListAsync(cancellationToken);
//        if (votes is null) return 0;

//        return votes.Count;
//    }
//}