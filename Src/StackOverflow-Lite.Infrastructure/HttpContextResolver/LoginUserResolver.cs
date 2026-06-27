using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace StackOverflow_Lite.Infrastructure.HttpContextResolver;

public class LoginUserResolver(IHttpContextAccessor context)
{
    public Guid? GetLoginUserId()
    {
        var claim = context.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(claim, out var userId) ? userId : null;
    }
}
