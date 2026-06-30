using Dapper;
using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using StackOverflow_Lite.Domain.Entities;
using System.Collections.ObjectModel;
using System.Data;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetQuestionsByTags;

/// <summary>
/// QueryHandler for searching questions by tags
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class GetQuestionByTagsQueryHandler(ISqlConnectionFactory connectionFactory)
    : IQueryHandler<GetQuestionByTagsQuery, ErrorOr<IEnumerable<QuestionDto>>>
{
    public async Task<ErrorOr<IEnumerable<QuestionDto>>> Handle(GetQuestionByTagsQuery request, CancellationToken cancellationToken)
    {
        if (request.Tags is null || !request.Tags.Any())
        {
            return Enumerable.Empty<QuestionDto>().ToErrorOr();
        }

        using IDbConnection connection = connectionFactory.CreateConnection();

        var normalizedTags = request.Tags.Select(t => t.ToLower()).ToArray();

        // One query that filters matching questions, groups them to verify all tags match,
        // and bundles up their authors, accepted answers count, and tag strings.
        const string fetchQuestionsByTagsSql = @"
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
            INNER JOIN ""QuestionTags"" qt ON q.""Id"" = qt.""QuestionId""
            INNER JOIN ""Tags"" t ON qt.""TagId"" = t.""Id""
            GROUP BY q.""Id"", q.""Title"", q.""Description"", u.""UserName""
            HAVING COUNT(DISTINCT CASE WHEN LOWER(t.""Name"") = ANY(@NormalizedTags) THEN t.""Id"" END) = @TargetTagCount;";

        var rawRows = await connection.QueryAsync<RawQuestionTagRow>(fetchQuestionsByTagsSql, new
        {
            NormalizedTags = normalizedTags,
            TargetTagCount = normalizedTags.Length 
        });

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
                row.AcceptedAnswerCount,
                tagsList
            );
        });

        return responseQuestions.ToList();
    }

    private class RawQuestionTagRow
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

/// below query handler without dapper

//public class GetQuestionByTagsQueryHandler(
//    IApplicationDbContext dbContext,
//    IUserService userService) : IQueryHandler<GetQuestionByTagsQuery, ErrorOr<IEnumerable<QuestionDto>>>
//{
//    public async Task<ErrorOr<IEnumerable<QuestionDto>>> Handle(GetQuestionByTagsQuery request, CancellationToken cancellationToken)
//    {
//        var questions = new List<Question>();
//        var responseQuestions = new Collection<QuestionDto>();
//        if (request.Tags is null) return responseQuestions;

//        foreach (var tag in request.Tags)
//        {
//            var dbTag = await dbContext.Tags
//                                       .AsNoTracking()
//                                       .Where(t => t.Name.ToLower() == tag.ToLower())
//                                       .FirstOrDefaultAsync(cancellationToken);
//            if (dbTag is null) continue;
//            var tagQuestions = await dbContext.QuestionTags
//                                              .Where(qt => qt.TagId == dbTag.Id)
//                                              .Select(qt => qt.Question)
//                                              .ToListAsync(cancellationToken);
//            questions.AddRange(tagQuestions);
//        }

//        foreach (var question in questions)
//        {
//            var auther = await userService.GetUserByIdAsync(question.AutherId.ToString());
//            if (auther is null) continue;
//            var tags = await dbContext.QuestionTags
//                                      .Where(qt => qt.QuestionId == question.Id)
//                                      .Select(qt => qt.Tag.Name)
//                                      .ToListAsync(cancellationToken);
//            responseQuestions.Add(new QuestionDto(
//                question.Id.ToString(),
//                question.Title,
//                question.Description,
//                auther.UserName,
//                question.Score,
//                question.AcceptedAnswers.Count,
//                tags
//                ));
//        }

//        return responseQuestions;
//    }
//}