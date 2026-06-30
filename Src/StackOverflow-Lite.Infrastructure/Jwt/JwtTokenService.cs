using Microsoft.IdentityModel.Tokens;
using StackOverflow_Lite.Infrastructure.Intrfaces;
using StackOverflow_Lite.Infrastructure.JWT.Configure;
using StackOverflow_Lite.Infrastructure.Persistance.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StackOverflow_Lite.Infrastructure.Jwt;

/// <summary>
/// JWT token service for generating JWT Token for authenticated user
/// </summary>
/// <param name="settings"></param>
public class JwtTokenService(JwtSettings settings) : ITokenService
{
    public string GenerateToken(ApplicationUser user)
    {
        var handler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(settings.Secret);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(ClaimTypes.Name, user.UserName!)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            Expires = DateTime.UtcNow.AddDays(settings.ExpiryInDays),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
        };

        var token = handler.CreateToken(tokenDescriptor);
        return handler.WriteToken(token);
    }
}
