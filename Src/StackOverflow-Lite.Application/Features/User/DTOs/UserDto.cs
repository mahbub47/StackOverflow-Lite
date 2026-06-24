namespace StackOverflow_Lite.Application.Features.User.DTOs;

public record UserDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string UserName
);
