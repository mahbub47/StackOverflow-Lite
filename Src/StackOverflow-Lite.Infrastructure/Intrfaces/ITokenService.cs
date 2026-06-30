using StackOverflow_Lite.Infrastructure.Persistance.Identity;

namespace StackOverflow_Lite.Infrastructure.Intrfaces;

/// <summary>
/// Contract for a token service
/// </summary>
public interface ITokenService
{
    string GenerateToken(ApplicationUser user);
}
