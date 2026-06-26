using ErrorOr;

namespace StackOverflow_Lite.Application.Features.User;

public static class UserErrors
{
    public static Error UserNotFound => Error.NotFound("User.UserNotFound", "User not found");
}
