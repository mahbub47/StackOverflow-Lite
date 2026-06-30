
namespace StackOverflow_Lite.Application.Features.User.DTOs;

/// <summary>
/// DTO for returning user profile
/// </summary>
/// <param name="Id"></param>
/// <param name="Name"></param>
/// <param name="UserName"></param>
/// <param name="Email"></param>
/// <param name="ReputationScore"></param>
public record UserProfileDto(Guid Id,
    string Name,
    string UserName,
    string Email,
    int ReputationScore);
