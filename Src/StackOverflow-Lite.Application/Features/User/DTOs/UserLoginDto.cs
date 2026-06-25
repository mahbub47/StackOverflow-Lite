namespace StackOverflow_Lite.Application.Features.User.DTOs;

public record UserLoginDto(string Token, string Expiry, string UserId);
