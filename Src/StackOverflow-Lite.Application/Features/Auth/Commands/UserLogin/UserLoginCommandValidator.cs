using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Auth.Commands.UserLogin;

/// <summary>
/// validator fo the user login command
/// </summary>
public class UserLoginCommandValidator : AbstractValidator<UserLoginCommand>
{
    public UserLoginCommandValidator()
    {
        RuleFor(x => x.Email).EmailAddress().NotEmpty();

        RuleFor(x => x.Password).NotEmpty();
    }
}
