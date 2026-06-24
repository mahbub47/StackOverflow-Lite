using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflow_Lite.Application.Features.User.Commands.UserRegistration;
using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Host.Controllers;

[AllowAnonymous]
[Route("api/user-registration")]
public class UserRegistrationController : BaseApiController
{
    [HttpPost]
    public async Task<ActionResult<UserDto>> RegisterUser([FromBody]UserRegistrationCommand request)
    {
        return ToActionResult(await Mediator.Send(request));
    }
}
