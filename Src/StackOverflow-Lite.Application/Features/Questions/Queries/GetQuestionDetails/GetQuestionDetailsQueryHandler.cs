using Dapper;
using ErrorOr;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using System.Data;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionDetails;

/// <summary>
/// QueryHandler for getting specific question details
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class GetQuestionDetailsQueryHandler(ISqlConnectionFactory connectionFactory)
    : IQueryHandler<GetQuestionDetailsQuery, ErrorOr<QuestionDto>>
{
    public async Task<ErrorOr<QuestionDto>> Handle(GetQuestionDetailsQuery request, CancellationToken cancellationToken)
    {
        using IDbConnection connection = connectionFactory.CreateConnection();

        // Optimized query with DISTINCT inside STRING_AGG to fix duplicate tag rendering,
        // and a conditional COUNT CASE to pull only Accepted Answers.
        const string fetchQuestionDetailsSql = @"
            SELECT 
                q.""Id"" AS QuestionId,
                q.""Title"",
                q.""Description"",
                u.""UserName"" AS AuthorName,
                CAST(COALESCE(SUM(v.""Type""), 0) AS INTEGER) AS ""Score"",
                CAST(COUNT(DISTINCT CASE WHEN a.""IsAccepted"" = true THEN a.""Id"" END) AS INTEGER) AS ""AcceptedAnswerCount"",
                COALESCE(STRING_AGG(DISTINCT t.""Name"", ','), '') AS ""ConcatenatedTags""
            FROM ""Questions"" q
            LEFT JOIN ""Users"" u ON q.""AutherId"" = u.""Id""
            LEFT JOIN ""Votes"" v ON q.""Id"" = v.""QuestionId""
            LEFT JOIN ""Answers"" a ON q.""Id"" = a.""QuestionId""
            LEFT JOIN ""QuestionTags"" qt ON q.""Id"" = qt.""QuestionId""
            LEFT JOIN ""Tags"" t ON qt.""TagId"" = t.""Id""
            WHERE q.""Id"" = @QuestionId
            GROUP BY q.""Id"", q.""Title"", q.""Description"", u.""UserName"";";

        var rawRow = await connection.QueryFirstOrDefaultAsync<RawQuestionDetailRow>(
            fetchQuestionDetailsSql,
            new { request.QuestionId }
        );

        if (rawRow is null)
        {
            return QuestionErrors.QuestionNotFound;
        }

        var tagsList = string.IsNullOrWhiteSpace(rawRow.ConcatenatedTags)
            ? new List<string>()
            : rawRow.ConcatenatedTags.Split(',').ToList();

        return new QuestionDto(
            rawRow.QuestionId.ToString(),
            rawRow.Title,
            rawRow.Description,
            rawRow.AuthorName ?? "Unknown User",
            rawRow.Score,
            rawRow.AcceptedAnswerCount,
            tagsList
        );
    }

    private class RawQuestionDetailRow
    {
        public Guid QuestionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? AuthorName { get; set; }
        public int Score { get; set; }
        public int AcceptedAnswerCount { get; set; }
        public string ConcatenatedTags { get; set; } = string.Empty;
    }
}


/// below query handler without using Dapper

//public class GetQuestionDetailsQueryHandler(
//    IApplicationDbContext dbContext,
//    IUserService userService) : IQueryHandler<GetQuestionDetailsQuery, ErrorOr<QuestionDto>>
//{
//    public async Task<ErrorOr<QuestionDto>> Handle(GetQuestionDetailsQuery request, CancellationToken cancellationToken)
//    {
//        var question = await dbContext.Questions
//                                      .AsNoTracking()
//                                      .Where(q => q.Id == request.QuestionId)
//                                      .FirstOrDefaultAsync(cancellationToken);
//        if (question is null) return QuestionErrors.QuestionNotFound;

//        var auther = await userService.GetUserByIdAsync(question.AutherId.ToString());
//        if (auther is null) return UserErrors.UserNotFound;

//        var questionTags = await dbContext.QuestionTags
//                                          .AsNoTracking()
//                                          .Where(qt => qt.QuestionId == question.Id)
//                                          .ToListAsync(cancellationToken);
//        var answers = await dbContext.Answers.AsNoTracking().Where(a => a.QuestionId == question.Id).ToListAsync(cancellationToken);

//        var responseTags = new List<string>();

//        foreach (var qt in questionTags)
//        {
//            var tag = await dbContext.Tags
//                                     .AsNoTracking()
//                                     .Where(t => t.Id == qt.TagId)
//                                     .FirstOrDefaultAsync(cancellationToken);
//            responseTags.Add(tag?.Name ?? "unknown");
//        }

//        return new QuestionDto(
//            question.Id.ToString(),
//            question.Title,
//            question.Description,
//            auther.UserName,
//            question.Score,
//            question.AcceptedAnswers.Count,
//            responseTags);
//    }
//}
