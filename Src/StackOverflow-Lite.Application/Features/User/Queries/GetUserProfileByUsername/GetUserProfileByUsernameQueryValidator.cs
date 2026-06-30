using FluentValidation;

namespace StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileByUsername;

/// <summary>
/// validator for GetUserProfileByUsernameQuery
/// </summary>
public class GetUserProfileByUsernameQueryValidator : AbstractValidator<GetUserProfileByUsernameQuery>
{
    public GetUserProfileByUsernameQueryValidator()
    {
        RuleFor(x => x.username).NotEmpty();
    }
}
