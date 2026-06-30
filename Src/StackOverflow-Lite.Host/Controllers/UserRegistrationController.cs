using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflow_Lite.Application.Features.User.Commands.UserRegistration;
using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Host.Controllers;

/// <summary>
/// API controller for Registering user on the platform
/// </summary>
[AllowAnonymous]
[Route("api/user-registration")]
public class UserRegistrationController : BaseApiController
{
    /// <summary>
    /// Registers a new user with the provided registration details.
    /// </summary>
    /// <param name="request">The user registration command containing user details.</param>
    /// <returns>An ActionResult containing the registered user data.</returns>
    [HttpPost]
    public async Task<ActionResult<UserDto>> RegisterUser([FromBody]UserRegistrationCommand request)
    {
        return ToActionResult(await Mediator.Send(request));
    }
}
