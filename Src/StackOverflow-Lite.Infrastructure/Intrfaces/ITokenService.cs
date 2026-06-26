using StackOverflow_Lite.Infrastructure.Persistance.Identity;

namespace StackOverflow_Lite.Infrastructure.Intrfaces;

public interface ITokenService
{
    string GenerateToken(ApplicationUser user);
}
