using FluentValidation;

namespace StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileById;

public class GetUserProfileByIdQueryValidator : AbstractValidator<GetUserProfileByIdQuery>
{
    public GetUserProfileByIdQueryValidator()
    {
        RuleFor(x => x.id).NotEmpty();
    }
}
