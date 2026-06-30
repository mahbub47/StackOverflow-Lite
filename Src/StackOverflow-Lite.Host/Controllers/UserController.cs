using Microsoft.AspNetCore.Mvc;
using StackOverflow_Lite.Application.Features.User.DTOs;
using StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileById;
using StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileByUsername;

namespace StackOverflow_Lite.Host.Controllers;

/// <summary>
/// API Controller for managing User related data
/// </summary>
[Route("api/users")]
public class UserController : BaseApiController
{
    /// <summary>
    /// Retrieves a user profile by user identifier.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>An ActionResult containing the user profile data.</returns>
    [HttpGet("{userId}")]
    public async Task<ActionResult<UserProfileDto>> GetUserProfile([FromRoute]Guid userId)
    {
        var request = new GetUserProfileByIdQuery(userId);
        return ToActionResult(await Mediator.Send(request));
    }

    /// <summary>
    /// Retrieves a user profile by username.
    /// </summary>
    /// <param name="username">The username of the user whose profile is requested.</param>
    /// <returns>An ActionResult containing the user profile data.</returns>
    [HttpGet("profile/{username}")]
    public async Task<ActionResult<UserProfileDto>> GetUserProfileByName([FromRoute]string username)
    {
        var request = new GetUserProfileByUsernameQuery(username);
        return ToActionResult(await Mediator.Send(request));
    }
}
