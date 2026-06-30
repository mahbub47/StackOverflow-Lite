using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileByUsername;

/// <summary>
/// Query for fetching user profile by username
/// </summary>
/// <param name="username"></param>
public record GetUserProfileByUsernameQuery(string username) : IQuery<ErrorOr<UserProfileDto>>;
