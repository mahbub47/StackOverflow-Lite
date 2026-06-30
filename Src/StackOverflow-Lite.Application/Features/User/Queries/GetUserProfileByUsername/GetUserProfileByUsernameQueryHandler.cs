using Dapper;
using ErrorOr;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.User.DTOs;
using System.Data;

namespace StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileByUsername;

/// <summary>
/// QueryHandler for fetching user profile by username
/// </summary>
/// <param name="userService"></param>
/// <param name="dbContext"></param>
public class GetUserProfileByUsernameQueryHandler(ISqlConnectionFactory connectionFactory)
    : IQueryHandler<GetUserProfileByUsernameQuery, ErrorOr<UserProfileDto>>
{
    public async Task<ErrorOr<UserProfileDto>> Handle(GetUserProfileByUsernameQuery request, CancellationToken cancellationToken)
    {
        using IDbConnection connection = connectionFactory.CreateConnection();

        // Single optimized query filtering by lowercase UserName with joined ReputationScore
        const string fetchUserProfileSql = @"
            SELECT 
                u.""Id"" AS UserId,
                (u.""FirstName"" || ' ' || u.""LastName"") AS ""FullName"",
                u.""UserName"",
                u.""Email"",
                COALESCE(r.""ReputationScore"", 0) AS ""ReputationScore""
            FROM ""Users"" u
            LEFT JOIN ""UserReputations"" r ON u.""Id"" = r.""UserId""
            WHERE LOWER(u.""UserName"") = LOWER(@Username);";

        var rawProfile = await connection.QueryFirstOrDefaultAsync<RawUserProfileRow>(
            fetchUserProfileSql,
            new { request.Username }
        );

        if (rawProfile is null)
        {
            return UserErrors.UserNotFound;
        }

        return new UserProfileDto(
            rawProfile.UserId,
            rawProfile.FullName,
            rawProfile.UserName,
            rawProfile.Email,
            rawProfile.ReputationScore
        );
    }

    private class RawUserProfileRow
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int ReputationScore { get; set; }
    }
}


/// below query handler without Dapper

//public class GetUserProfileByUsernameQueryHandler(
//    IUserService userService,
//    IApplicationDbContext dbContext) : IQueryHandler<GetUserProfileByUsernameQuery, ErrorOr<UserProfileDto>>
//{
//    public async Task<ErrorOr<UserProfileDto>> Handle(GetUserProfileByUsernameQuery request, CancellationToken cancellationToken)
//    {
//        var user = await userService.GetUserByUsernameAsync(request.Username);
//        if (user is null) return UserErrors.UserNotFound;

//        var userReputation = await dbContext.UserReputations
//                                            .AsNoTracking()
//                                            .Where(r => r.UserId == user.Id)
//                                            .FirstOrDefaultAsync(cancellationToken);

//        return new UserProfileDto(
//            user.Id,
//            $"{user.FirstName} {user.LastName}",
//            user.UserName,
//            user.Email,
//            userReputation!.ReputationScore);
//    }
//}