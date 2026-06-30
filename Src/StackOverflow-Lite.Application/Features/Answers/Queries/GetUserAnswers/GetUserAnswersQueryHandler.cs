using Dapper;
using ErrorOr;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Answers.DTOs;
using StackOverflow_Lite.Application.Features.Auth;
using System.Data;

namespace StackOverflow_Lite.Application.Features.Answers.Queries.GetUserAnswers;

/// <summary>
/// QueryHandler for fetching all the answers posted by the logged in user
/// </summary>
/// <param name="dbContext"></param>
/// <param name="userService"></param>
public class GetUserAnswersQueryHandler(
    ISqlConnectionFactory connectionFactory,
    IUserService userService) : IQueryHandler<GetUserAnswersQuery, ErrorOr<IEnumerable<AnswerDto>>>
{
    public async Task<ErrorOr<IEnumerable<AnswerDto>>> Handle(GetUserAnswersQuery request, CancellationToken cancellationToken)
    {
        using IDbConnection connection = connectionFactory.CreateConnection();

        var user = await userService.GetloginUserAsync();
        if (user is null) return AuthErrors.UnauthorizedError;

        //string cacheKey = $"user:answers:{user.Id}";

        //var cachedAnswers = await cachedService.GetAsync<IEnumerable<AnswerDto>>(cacheKey, cancellationToken);
        //if (cachedAnswers is not null)
        //{
        //    return cachedAnswers.ToList();
        //}

        const string fetchAnswersByUserId = @"
            SELECT 
                a.""Id"" AS AnswerId, 
                a.""Description"", 
                a.""IsAccepted"", 
                a.""PostedAt"",
                CAST(COALESCE(SUM(v.""Type""), 0) AS INTEGER) AS ""Score""
            FROM ""Answers"" a
            LEFT JOIN ""Votes"" v ON a.""Id"" = v.""AnswerId""
            WHERE a.""AutherId"" = @UserId
            GROUP BY a.""Id"", a.""Description"", a.""IsAccepted"", a.""PostedAt"";";

        var rawAnswers = await connection.QueryAsync<RawAnswerRow>(fetchAnswersByUserId, new { UserId = user.Id });

        var responseAnswers = rawAnswers.Select(answerRow => new AnswerDto(
            answerRow.AnswerId.ToString(),
            answerRow.Description,
            answerRow.IsAccepted,
            user,
            answerRow.PostedAt,
            answerRow.Score));

        //await cachedService.SetAsync(cacheKey, responseAnswers, TimeSpan.FromMinutes(2));

        return responseAnswers.ToList();
    }

    private class RawAnswerRow
    {
        public Guid AnswerId { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsAccepted { get; set; }
        public DateTime PostedAt { get; set; }
        public int Score { get; set; }
    }
}

/// Below the CommandHandler without using dapper

//public class GetUserAnswersQueryHandler(
//    IApplicationDbContext dbContext,
//    IUserService userService) : IQueryHandler<GetUserAnswersQuery, ErrorOr<IEnumerable<AnswerDto>>>
//{
//    public async Task<ErrorOr<IEnumerable<AnswerDto>>> Handle(GetUserAnswersQuery request, CancellationToken cancellationToken)
//    {
//        var user = await userService.GetloginUserAsync();
//        if (user is null) return AuthErrors.UnauthorizedError;

//        var answers = await dbContext.Answers
//                                     .AsNoTracking()
//                                     .Where(a => a.AutherId == user.Id)
//                                     .ToListAsync(cancellationToken);

//        var responseAnswers = new Collection<AnswerDto>();

//        foreach (var answer in answers)
//        {
//            responseAnswers.Add(new AnswerDto(
//                answer.Id.ToString(),
//                answer.Description,
//                answer.IsAccepted,
//                user,
//                answer.PostedAt,
//                answer.Score));
//        }

//        return responseAnswers;
//    }
//}