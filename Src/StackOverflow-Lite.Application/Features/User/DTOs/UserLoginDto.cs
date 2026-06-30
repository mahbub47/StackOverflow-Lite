namespace StackOverflow_Lite.Application.Features.User.DTOs;

/// <summary>
/// DTO for returing token after user login
/// </summary>
/// <param name="Token"></param>
/// <param name="Expiry"></param>
/// <param name="UserId"></param>
public record UserLoginDto(string Token, string Expiry, string UserId);
