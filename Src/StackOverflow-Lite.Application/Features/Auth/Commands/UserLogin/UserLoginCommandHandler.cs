using StackOverflow_Lite.Application.Features.User.DTOs;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Contracts;
using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Auth.Commands.UserLogin;

/// <summary>
/// CommandHandler for user login command
/// </summary>
/// <param name="userService"></param>
public class UserLoginCommandHandler(IUserService userService) : ICommandHandler<UserLoginCommand, ErrorOr<UserLoginDto>>
{
    public async Task<ErrorOr<UserLoginDto>> Handle(UserLoginCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await userService.UserLoginAsync(request.Email, request.Password);
            if (result == null) return AuthErrors.InvalidCredentials;

            return result;
        }
        catch
        {
            return AuthErrors.InvalidCredentials;
        }
    }
}
