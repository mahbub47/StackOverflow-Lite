using Core.Abstraction_Lite.Application.Abstraction.Core;
using ErrorOr;
using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileById;

/// <summary>
/// Query for fetching user profile by user id
/// </summary>
/// <param name="id"></param>
public record GetUserProfileByIdQuery(Guid UserId) : IQuery<ErrorOr<UserProfileDto>>;
