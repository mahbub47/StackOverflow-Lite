using StackOverflow_Lite.Domain.Entities;

namespace StackOverflow_Lite.Application.Features.User.DTOs;

public class UserProfileDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int ReputationScore { get; set; }
}
