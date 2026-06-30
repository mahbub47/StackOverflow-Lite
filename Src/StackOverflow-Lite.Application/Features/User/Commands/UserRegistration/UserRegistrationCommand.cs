using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Features.User.Commands.UserRegistration;

/// <summary>
/// Command for user registration
/// </summary>
/// <param name="FirstName"></param>
/// <param name="LastName"></param>
/// <param name="UserName"></param>
/// <param name="Email"></param>
/// <param name="Password"></param>
public record UserRegistrationCommand(
    string FirstName,
    string LastName,
    string UserName,
    string Email,
    string Password
    ) : ICommand<ErrorOr<UserDto>>, ITransactionalCommand;
