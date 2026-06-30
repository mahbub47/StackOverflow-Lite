using Dapper;
using ErrorOr;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using System.Data;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetAllQuestions;

/// <summary>
/// QueryHandler for fetching all questions from the database
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class GetAllQuestionQueryHandler(ISqlConnectionFactory connectionFactory)
    : IQueryHandler<GetAllQuestionQuery, ErrorOr<IEnumerable<QuestionDto>>>
{
    public async Task<ErrorOr<IEnumerable<QuestionDto>>> Handle(GetAllQuestionQuery request, CancellationToken cancellationToken)
    {
        using IDbConnection connection = connectionFactory.CreateConnection();

        // One massive, highly optimized query that joins, aggregates tags, computes scores, and counts answers
        const string fetchAllQuestionsSql = @"
            SELECT 
                q.""Id"" AS QuestionId,
                q.""Title"",
                q.""Description"",
                u.""UserName"" AS AuthorName,
                CAST(COALESCE(SUM(v.""Type""), 0) AS INTEGER) AS ""Score"",
                CAST(COUNT(DISTINCT a.""Id"") AS INTEGER) AS ""AnswersCount"",
                COALESCE(STRING_AGG(t.""Name"", ','), '') AS ""ConcatenatedTags""
            FROM ""Questions"" q
            LEFT JOIN ""Users"" u ON q.""AutherId"" = u.""Id""
            LEFT JOIN ""Votes"" v ON q.""Id"" = v.""QuestionId""
            LEFT JOIN ""Answers"" a ON q.""Id"" = a.""QuestionId""
            LEFT JOIN ""QuestionTags"" qt ON q.""Id"" = qt.""QuestionId""
            LEFT JOIN ""Tags"" t ON qt.""TagId"" = t.""Id""
            GROUP BY q.""Id"", q.""Title"", q.""Description"", u.""UserName"";";

        var rawRows = await connection.QueryAsync<RawQuestionRow>(fetchAllQuestionsSql);

        var responseQuestions = rawRows.Select(row =>
        {
            var tagsList = string.IsNullOrWhiteSpace(row.ConcatenatedTags)
                ? new List<string>()
                : row.ConcatenatedTags.Split(',').ToList();

            return new QuestionDto(
                row.QuestionId.ToString(),
                row.Title,
                row.Description,
                row.AuthorName ?? "Unknown User",
                row.Score,
                row.AnswersCount,
                tagsList
            );
        });

        return responseQuestions.ToList();
    }

    private class RawQuestionRow
    {
        public Guid QuestionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? AuthorName { get; set; }
        public int Score { get; set; }
        public int AnswersCount { get; set; }
        public string ConcatenatedTags { get; set; } = string.Empty;
    }
}


/// below command handler without dapper

//public class GetAllQuestionQueryHandler(
//    IApplicationDbContext dbContext,
//    IUserService userService) : IQueryHandler<GetAllQuestionQuery, ErrorOr<IEnumerable<QuestionDto>>>
//{
//    public async Task<ErrorOr<IEnumerable<QuestionDto>>> Handle(GetAllQuestionQuery request, CancellationToken cancellationToken)
//    {
//        var questions = await dbContext.Questions.AsNoTracking().ToListAsync();
//        if (!questions.Any()) return new Collection<QuestionDto>();

//        var responseQuestions = new Collection<QuestionDto>();

//        foreach (var question in questions)
//        {
//            var user = await userService.GetUserByIdAsync(question.AutherId.ToString());
//            if (user == null) continue;
//            var questionTags = await dbContext.QuestionTags.AsNoTracking().Where(qt => qt.QuestionId == question.Id).ToListAsync(cancellationToken);
//            var responseTags = new List<string>();

//            foreach (var qt in questionTags)
//            {
//                var tag = await dbContext.Tags.AsNoTracking().Where(t => t.Id == qt.TagId).FirstOrDefaultAsync(cancellationToken);
//                responseTags.Add(tag?.Name ?? "unknown");
//            }
//            responseQuestions.Add(new QuestionDto(
//                question.Id.ToString(),
//                question.Title,
//                question.Description,
//                user.UserName,
//                question.Score,
//                question.Answers.Count,
//                responseTags));
//        }

//        return responseQuestions;
//    }
//}
