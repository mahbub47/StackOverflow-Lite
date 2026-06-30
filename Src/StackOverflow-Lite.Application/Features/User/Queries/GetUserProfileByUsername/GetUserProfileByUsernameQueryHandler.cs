using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileByUsername;

/// <summary>
/// QueryHandler for fetching user profile by username
/// </summary>
/// <param name="userService"></param>
/// <param name="dbContext"></param>
public class GetUserProfileByUsernameQueryHandler(
    IUserService userService, 
    IApplicationDbContext dbContext) : IQueryHandler<GetUserProfileByUsernameQuery, ErrorOr<UserProfileDto>>
{
    public async Task<ErrorOr<UserProfileDto>> Handle(GetUserProfileByUsernameQuery request, CancellationToken cancellationToken)
    {
        var user = await userService.GetUserByUsernameAsync(request.Username);
        if (user is null) return UserErrors.UserNotFound;

        var userReputation = await dbContext.UserReputations
                                            .AsNoTracking()
                                            .Where(r => r.UserId == user.Id)
                                            .FirstOrDefaultAsync(cancellationToken);

        return new UserProfileDto(
            user.Id,
            $"{user.FirstName} {user.LastName}",
            user.UserName,
            user.Email,
            userReputation!.ReputationScore);
    }
}
