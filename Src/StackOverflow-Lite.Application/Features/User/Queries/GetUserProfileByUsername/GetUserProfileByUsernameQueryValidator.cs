using FluentValidation;

namespace StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileByUsername;

public class GetUserProfileByUsernameQueryValidator : AbstractValidator<GetUserProfileByUsernameQuery>
{
    public GetUserProfileByUsernameQueryValidator()
    {
        RuleFor(x => x.username).NotEmpty();
    }
}
