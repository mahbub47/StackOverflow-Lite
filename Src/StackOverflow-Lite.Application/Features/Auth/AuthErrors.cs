using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Auth;

public static class AuthErrors
{
    public static Error InvalidCredentials => Error.Unauthorized("Auth.InvalidCredentials", "Invalid email or password");
    public static Error EmailAlreadyRegistered => Error.Unauthorized("Auth.EmailAlreadyRegistered", "Email is already registered");
    public static Error IdentityCreationFailed => Error.Unauthorized("Auth.IdentityCreationFailed", "Failed to create Identity user");
}
