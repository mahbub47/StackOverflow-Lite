using ErrorOr;

namespace StackOverflow_Lite.Application.Features.Auth;

/// <summary>
/// Custom Authentication related errors
/// </summary>
public static class AuthErrors
{
    public static Error InvalidCredentials => Error.Validation("Auth.InvalidCredentials", "Invalid email or password");
    public static Error EmailAlreadyRegistered => Error.Conflict("Auth.EmailAlreadyRegistered", "Email is already registered");
    public static Error IdentityCreationFailed => Error.Unexpected("Auth.IdentityCreationFailed", "Failed to create Identity user");
    public static Error UnauthorizedError => Error.Unauthorized("Auth.Unauthorized", "Please logged in with valid credentials");
}
