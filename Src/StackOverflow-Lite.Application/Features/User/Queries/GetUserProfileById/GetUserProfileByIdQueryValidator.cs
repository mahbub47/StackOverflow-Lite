using FluentValidation;

namespace StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileById;

/// <summary>
/// validator for GetUserProfileByIdQuery
/// </summary>
public class GetUserProfileByIdQueryValidator : AbstractValidator<GetUserProfileByIdQuery>
{
    public GetUserProfileByIdQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
