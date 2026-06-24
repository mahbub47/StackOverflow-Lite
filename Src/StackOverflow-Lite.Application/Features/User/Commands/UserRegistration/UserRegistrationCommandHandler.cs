using StackOverflow_Lite.Application.Features.User.DTOs;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.Auth;
using StackOverflow_Lite.Application.Contracts;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.User.Commands.UserRegistration;

public class UserRegistrationCommandHandler(IUserService userService) : ICommandHandler<UserRegistrationCommand, ErrorOr<UserDto>>
{
    public async Task<ErrorOr<UserDto>> Handle(UserRegistrationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var existingUser = await userService.FindUserByEmailAsync(request.Email);
            if (existingUser is not null) return AuthErrors.EmailAlreadyRegistered;

            var user = await userService.CreateUserAsync(
                request.FirstName,
                request.LastName,
                request.UserName,
                request.Email,
                request.Password);

            if (user is null) return AuthErrors.IdentityCreationFailed;

            return new UserDto(user.Id, user.FirstName, user.LastName, user.Email, user.UserName);
        }
        catch
        {
            return AuthErrors.IdentityCreationFailed;
        }
    }
}
