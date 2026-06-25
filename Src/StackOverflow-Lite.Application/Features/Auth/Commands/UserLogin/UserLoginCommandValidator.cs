using FluentValidation;

namespace StackOverflow_Lite.Application.Features.Auth.Commands.UserLogin;

public class UserLoginCommandValidator : AbstractValidator<UserLoginCommand>
{
    public UserLoginCommandValidator()
    {
        RuleFor(x => x.Email).EmailAddress().NotEmpty();

        RuleFor(x => x.Password).NotEmpty();
    }
}
