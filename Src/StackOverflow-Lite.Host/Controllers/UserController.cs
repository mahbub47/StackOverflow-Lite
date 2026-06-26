using Microsoft.AspNetCore.Mvc;
using StackOverflow_Lite.Application.Features.User.DTOs;
using StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileById;
using StackOverflow_Lite.Application.Features.User.Queries.GetUserProfileByUsername;

namespace StackOverflow_Lite.Host.Controllers;

[Route("api/users")]
public class UserController : BaseApiController
{
    [HttpGet("{id}")]
    public async Task<ActionResult<UserProfileDto>> GetUserProfile([FromRoute]string id)
    {
        var request = new GetUserProfileByIdQuery(id);
        return ToActionResult(await Mediator.Send(request));
    }

    [HttpGet("profile/{username}")]
    public async Task<ActionResult<UserProfileDto>> GetUserProfileByName([FromRoute] string username)
    {
        var request = new GetUserProfileByUsernameQuery(username);
        return ToActionResult(await Mediator.Send(request));
    }
}
