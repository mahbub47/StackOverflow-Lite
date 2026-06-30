using StackOverflow_Lite.Application.Features.Auth.Commands.UserLogin;
using StackOverflow_Lite.Application.Features.User.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace StackOverflow_Lite.Host.Controllers;

/// <summary>
/// API Controller for user Authentication
/// </summary>
[AllowAnonymous]
[Route("api/auth/login")]
public class AuthController : BaseApiController
{
    /// <summary>
    /// Authenticates a user with the provided credentials.
    /// </summary>
    /// <param name="request">The login command containing user credentials.</param>
    /// <returns>An action result containing the user login data.</returns>
    [HttpPost]
    public async Task<ActionResult<UserLoginDto>> Login([FromBody] UserLoginCommand request)
    {
        return ToActionResult(await Mediator.Send(request));
    }
}
