namespace StackOverflow_Lite.Application.Features.User.DTOs;

/// <summary>
/// DTO for returning user details
/// </summary>
/// <param name="Id"></param>
/// <param name="FirstName"></param>
/// <param name="LastName"></param>
/// <param name="Email"></param>
/// <param name="UserName"></param>
public record UserDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string UserName
);
