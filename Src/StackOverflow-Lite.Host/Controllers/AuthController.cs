using StackOverflow_Lite.Application.Features.Auth.Commands.UserLogin;
using StackOverflow_Lite.Application.Features.User.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace StackOverflow_Lite.Host.Controllers;

[AllowAnonymous]
[Route("api/auth/login")]
public class AuthController : BaseApiController
{
    [HttpPost]
    public async Task<ActionResult<UserLoginDto>> Login([FromBody] UserLoginCommand request)
    {
        return ToActionResult(await Mediator.Send(request));
    }
}
