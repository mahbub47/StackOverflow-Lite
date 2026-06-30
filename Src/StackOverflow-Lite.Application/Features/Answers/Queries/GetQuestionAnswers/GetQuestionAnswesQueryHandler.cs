using Dapper;
using ErrorOr;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Answers.DTOs;
using StackOverflow_Lite.Application.Features.Questions;
using StackOverflow_Lite.Application.Features.User.DTOs;
using System.Data;

namespace StackOverflow_Lite.Application.Features.Answers.Queries.GetQuestionAnswers;

/// <summary>
/// QueryHandler for fetching all answers for a specific question
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class GetQuestionAnswesQueryHandler(
    ISqlConnectionFactory connectionFactory) : IQueryHandler<GetQuestionAnswesQuery, ErrorOr<IEnumerable<AnswerDto>>>
{
    public async Task<ErrorOr<IEnumerable<AnswerDto>>> Handle(GetQuestionAnswesQuery request, CancellationToken cancellationToken)
    {
        using IDbConnection connection = connectionFactory.CreateConnection();

        //string cacheKey = $"questions:Answers:{request.QuestionId}";

        //var cachedAnswers = await cachedService.GetAsync<IEnumerable<AnswerDto>>(cacheKey, cancellationToken);
        //if(cachedAnswers is not null)
        //{
        //    return cachedAnswers.ToList();
        //}

        const string checkQuestionSql = $"SELECT EXISTS(SELECT 1 FROM \"Questions\" WHERE \"Id\" = @QuestionId);";

        bool questionExist = await connection.ExecuteScalarAsync<bool>(checkQuestionSql, new { request.QuestionId });
        if (!questionExist) return QuestionErrors.QuestionNotFound;

        const string fetchAnswersWithAuthorsSql = @"
            SELECT 
                a.""Id"" AS AnswerId, 
                a.""Description"", 
                a.""IsAccepted"", 
                a.""AutherId"", 
                a.""PostedAt"",
                CAST(COALESCE(SUM(v.""Type""), 0) AS INTEGER) AS ""Score"",
                u.""Id"" AS UserId,
                u.""FirstName"",
                u.""LastName"",
                u.""UserName"",
                u.""Email""
            FROM ""Answers"" a
            LEFT JOIN ""Votes"" v ON a.""Id"" = v.""AnswerId""
            LEFT JOIN ""Users"" u ON a.""AutherId"" = u.""Id""
            WHERE a.""QuestionId"" = @QuestionId
            GROUP BY a.""Id"", a.""Description"", a.""IsAccepted"", a.""AutherId"", a.""PostedAt"", u.""Id"", u.""UserName"", u.""Email"";";

        var result = await connection.QueryAsync<RawAnswerRow, RawUserRow, AnswerDto>(
            fetchAnswersWithAuthorsSql,
            (answerRow, userRow) =>
            {
                var userDto = new UserDto(
                    userRow.UserId,
                    userRow.FirstName,
                    userRow.LastName,
                    userRow.UserName,
                    userRow.Email);

                return new AnswerDto(
                    answerRow.AnswerId.ToString(),
                    answerRow.Description,
                    answerRow.IsAccepted,
                    userDto,
                    answerRow.PostedAt,
                    answerRow.Score
                    );
            },
            param: new { request.QuestionId },
            splitOn: "UserId" 
        );

        //await cachedService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(2));

        return result.ToList();
    }

    private class RawAnswerRow
    {
        public Guid AnswerId { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsAccepted { get; set; }
        public DateTime PostedAt { get; set; }
        public int Score { get; set; }
    }

    private class RawUserRow
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}


/// below Query hanndler code without dapper

//public class GetQuestionAnswesQueryHandler(
//    IApplicationDbContext dbContext,
//    IUserService userService) : IQueryHandler<GetQuestionAnswesQuery, ErrorOr<IEnumerable<AnswerDto>>>
//{
//    public async Task<ErrorOr<IEnumerable<AnswerDto>>> Handle(GetQuestionAnswesQuery request, CancellationToken cancellationToken)
//    {
//        var question = await dbContext.Questions
//                                      .AsNoTracking()
//                                      .Where(q => q.Id == request.QuestionId)
//                                      .FirstOrDefaultAsync(cancellationToken);
//        if (question is null) return QuestionErrors.QuestionNotFound;
//        var answers = await dbContext.Answers
//                                     .AsNoTracking()
//                                     .Where(a => a.QuestionId == question.Id)
//                                     .ToListAsync(cancellationToken);

//        var responseAnswers = new Collection<AnswerDto>();

//        foreach (var answer in answers)
//        {
//            var auther = await userService.GetUserByIdAsync(answer.AutherId.ToString());
//            if (auther is null) continue;
//            responseAnswers.Add(new AnswerDto(
//                answer.Id.ToString(),
//                answer.Description,
//                answer.IsAccepted,
//                auther,
//                answer.PostedAt,
//                answer.Score)
//            );
//        }

//        return responseAnswers;
//    }
//}
