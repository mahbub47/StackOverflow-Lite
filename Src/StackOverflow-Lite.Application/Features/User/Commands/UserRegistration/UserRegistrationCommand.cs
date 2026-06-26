using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Core.Abstraction;
using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Features.User.Commands.UserRegistration;

public record UserRegistrationCommand(
    string FirstName,
    string LastName,
    string UserName,
    string Email,
    string Password
    ) : ICommand<ErrorOr<UserDto>>, ITransactionalCommand;
