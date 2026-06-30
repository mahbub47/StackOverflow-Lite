using FluentValidation;

namespace StackOverflow_Lite.Application.Features.User.Commands.UserRegistration;

/// <summary>
/// validator for UserRegistrationCommand
/// </summary>
public class UserRegistrationCommandValidator : AbstractValidator<UserRegistrationCommand>
{
    public UserRegistrationCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty();

        RuleFor(x => x.LastName).NotEmpty();

        RuleFor(x => x.Email).NotEmpty();

        RuleFor(x => x.UserName).NotEmpty();

        RuleFor(x => x.Password).NotEmpty();

        RuleFor(x => x.Email).EmailAddress();
    }
}
