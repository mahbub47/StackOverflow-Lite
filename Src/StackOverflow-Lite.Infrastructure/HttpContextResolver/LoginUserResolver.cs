using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace StackOverflow_Lite.Infrastructure.HttpContextResolver;

/// <summary>
/// HttpContextAccessor for getting user id from the HTTP Context
/// </summary>
/// <param name="context"></param>
public class LoginUserResolver(IHttpContextAccessor context)
{
    public Guid? GetLoginUserId()
    {
        var claim = context.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(claim, out var userId) ? userId : null;
    }
}
