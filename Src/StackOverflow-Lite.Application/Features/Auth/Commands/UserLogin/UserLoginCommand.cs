using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Features.Auth.Commands.UserLogin;

public record UserLoginCommand(
    string Email,
    string Password
) : ICommand<ErrorOr<UserLoginDto>>;
