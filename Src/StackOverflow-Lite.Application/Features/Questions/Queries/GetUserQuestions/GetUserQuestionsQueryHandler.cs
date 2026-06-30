using Dapper;
using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Auth;
using StackOverflow_Lite.Application.Features.Questions.DTOs;
using System.Collections.ObjectModel;
using System.Data;

namespace StackOverflow_Lite.Application.Features.Questions.Queries.GetUserQuestions;

/// <summary>
/// QueryHandler for fetching all questions posted by the logged in user
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class GetUserQuestionsQueryHandler(
    ISqlConnectionFactory connectionFactory,
    IUserService userService) : IQueryHandler<GetUserQuestionsQuery, ErrorOr<IEnumerable<QuestionDto>>>
{
    public async Task<ErrorOr<IEnumerable<QuestionDto>>> Handle(GetUserQuestionsQuery request, CancellationToken cancellationToken)
    {
        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;

        using IDbConnection connection = connectionFactory.CreateConnection();

        // Query matching only questions authored by this logged-in user ID
        const string fetchUserQuestionsSql = @"
            SELECT 
                q.""Id"" AS QuestionId,
                q.""Title"",
                q.""Description"",
                CAST(COALESCE(SUM(v.""Type""), 0) AS INTEGER) AS ""Score"",
                CAST(COUNT(DISTINCT CASE WHEN a.""IsAccepted"" = true THEN a.""Id"" END) AS INTEGER) AS ""AcceptedAnswerCount"",
                COALESCE(STRING_AGG(DISTINCT t.""Name"", ','), '') AS ""ConcatenatedTags""
            FROM ""Questions"" q
            LEFT JOIN ""Votes"" v ON q.""Id"" = v.""QuestionId""
            LEFT JOIN ""Answers"" a ON q.""Id"" = a.""QuestionId""
            LEFT JOIN ""QuestionTags"" qt ON q.""Id"" = qt.""QuestionId""
            LEFT JOIN ""Tags"" t ON qt.""TagId"" = t.""Id""
            WHERE q.""AutherId"" = @UserId
            GROUP BY q.""Id"", q.""Title"", q.""Description"";";

        var rawRows = await connection.QueryAsync<RawUserQuestionRow>(
            fetchUserQuestionsSql,
            new { UserId = user.Id }
        );

        var responseQuestions = rawRows.Select(row =>
        {
            var tagsList = string.IsNullOrWhiteSpace(row.ConcatenatedTags)
                ? new List<string>()
                : row.ConcatenatedTags.Split(',').ToList();

            return new QuestionDto(
                row.QuestionId.ToString(),
                row.Title,
                row.Description,
                user.UserName, 
                row.Score,
                row.AcceptedAnswerCount,
                tagsList
            );
        });

        return responseQuestions.ToList();
    }

    private class RawUserQuestionRow
    {
        public Guid QuestionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Score { get; set; }
        public int AcceptedAnswerCount { get; set; }
        public string ConcatenatedTags { get; set; } = string.Empty;
    }
}


/// below query handler without Dapper

//public class GetUserQuestionsQueryHandler(
//    IApplicationDbContext dbContext,
//    IUserService userService) : IQueryHandler<GetUserQuestionsQuery, ErrorOr<IEnumerable<QuestionDto>>>
//{
//    public async Task<ErrorOr<IEnumerable<QuestionDto>>> Handle(GetUserQuestionsQuery request, CancellationToken cancellationToken)
//    {
//        var user = await userService.GetloginUserAsync();
//        if (user is null) return AuthErrors.UnauthorizedError;
//        var questions = await dbContext.Questions
//                                       .AsNoTracking()
//                                       .Where(q => q.AutherId == user.Id)
//                                       .ToListAsync(cancellationToken);

//        var responseQuestions = new Collection<QuestionDto>();

//        foreach (var question in questions)
//        {
//            var questionTags = await dbContext.QuestionTags
//                                              .AsNoTracking()
//                                              .Where(qt => qt.QuestionId == question.Id)
//                                              .ToListAsync(cancellationToken);
//            var listTags = new List<string>();
//            foreach (var qt in questionTags)
//            {
//                var tag = await dbContext.Tags
//                                         .AsNoTracking()
//                                         .Where(t => t.Id == qt.TagId)
//                                         .FirstOrDefaultAsync(cancellationToken);
//                listTags.Add(tag?.Name ?? "unknown");
//            }
//            responseQuestions.Add(new QuestionDto
//            (
//                question.Id.ToString(),
//                question.Title,
//                question.Description,
//                user.UserName,
//                question.Score,
//                question.AcceptedAnswers.Count(),
//                listTags
//            ));
//        }

//        return responseQuestions;
//    }
//}