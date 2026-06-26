using StackOverflow_Lite.Application.Features.User.DTOs;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Auth;
using StackOverflow_Lite.Application.Contracts;
using ErrorOr;
using StackOverflow_Lite.Domain.Entities;

namespace StackOverflow_Lite.Application.Features.User.Commands.UserRegistration;

public class UserRegistrationCommandHandler(
    IApplicationDbContext dbContext,
    IUserService userService) : ICommandHandler<UserRegistrationCommand, ErrorOr<UserDto>>
{
    public async Task<ErrorOr<UserDto>> Handle(UserRegistrationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.BeginTransactionAsync(cancellationToken);
            var existingUser = await userService.FindUserByEmailAsync(request.Email);
            if (existingUser is not null) return AuthErrors.EmailAlreadyRegistered;

            var user = await userService.CreateUserAsync(
                request.FirstName,
                request.LastName,
                request.UserName,
                request.Email,
                request.Password);

            if (user is null) return AuthErrors.IdentityCreationFailed;

            var userReputation = new UserReputation
            {
                UserId = user.Id,
                Upvotes = 0,
                Downvotes = 0,
                ReputationScore = 0,
            };

            await dbContext.UserReputations.AddAsync(userReputation);
            await dbContext.SaveChangesAsync();

            await dbContext.CommitTransactionAsync(cancellationToken);

            return new UserDto(user.Id, user.FirstName, user.LastName, user.Email, user.UserName);
        }
        catch
        {
            await dbContext.RollbackTransactionAsync(cancellationToken);
            return AuthErrors.IdentityCreationFailed;
        }
    }
}
