using ErrorOr;
using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileById;

/// <summary>
/// QueryHadler for fetching user profile by user id
/// </summary>
/// <param name="userService"></param>
/// <param name="dbContext"></param>
public class GetUserProfileByIdQueryHandler(
    IUserService userService, 
    IApplicationDbContext dbContext) : IQueryHandler<GetUserProfileByIdQuery, ErrorOr<UserProfileDto>>
{
    public async Task<ErrorOr<UserProfileDto>> Handle(GetUserProfileByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await userService.GetUserByIdAsync(request.UserId.ToString());
        if (user is null) return UserErrors.UserNotFound;

        var userReputation = await dbContext.UserReputations.AsNoTracking().Where(r => r.UserId == user.Id).FirstOrDefaultAsync();

        var userQuestions = await dbContext.Questions.AsNoTracking().Where(q => q.AutherId == user.Id).ToListAsync();
        var userAnswers = await dbContext.Answers.AsNoTracking().Where(a => a.AutherId == user.Id).ToListAsync();

        return new UserProfileDto(
            user.Id,
            $"{user.FirstName} {user.LastName}",
            user.UserName,
            user.Email,
            userReputation!.ReputationScore);
    }
}
