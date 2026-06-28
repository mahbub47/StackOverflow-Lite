using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileByUsername;

public class GetUserProfileByUsernameQueryHandler(
    IUserService userService, 
    IApplicationDbContext dbContext) : IQueryHandler<GetUserProfileByUsernameQuery, ErrorOr<UserProfileDto>>
{
    public async Task<ErrorOr<UserProfileDto>> Handle(GetUserProfileByUsernameQuery request, CancellationToken cancellationToken)
    {
        var user = await userService.GetUserByUsernameAsync(request.username);
        if (user is null) return UserErrors.UserNotFound;

        var userReputation = await dbContext.UserReputations.AsNoTracking().Where(r => r.UserId == user.Id).FirstOrDefaultAsync();

        return new UserProfileDto
        {
            Id = user.Id,
            Name = $"{user.FirstName} {user.LastName}",
            UserName = user.UserName,
            Email = user.Email,
            ReputationScore = userReputation!.ReputationScore
        };
    }
}
