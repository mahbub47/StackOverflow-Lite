using Microsoft.Extensions.Configuration;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Features.User.DTOs;
using StackOverflow_Lite.Infrastructure.Intrfaces;
using StackOverflow_Lite.Infrastructure.Persistance.Identity;
using StackOverflow_Lite.Infrastructure.Persistance.Identity.Interfaces;

namespace StackOverflow_Lite.Infrastructure.Persistance.Services;

public class UserService(
    IApplicationUserManager userManager, 
    ITokenService tokenService,
    IConfiguration configuration) : IUserService
{
    public async Task<UserDto> CreateUserAsync(
        string firstName, 
        string lastName, 
        string userName, 
        string email, 
        string password)
    {
        var user = new ApplicationUser
        {
            FirstName = firstName,
            LastName = lastName,
            UserName = userName,
            Email = email,
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded) return null!;
        return new UserDto(user.Id, user.FirstName, user.LastName, user.Email, user.UserName);
    }

    public async Task<UserDto> FindUserByEmailAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        if(user == null) return null!;
        return new UserDto(user.Id,user.FirstName,user.LastName, user.Email!, user.UserName!);
    }

    public async Task<UserLoginDto> UserLoginAsync(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if(user == null) return null!;

        var isValidPassword = await userManager.CheckPasswordAsync(user, password);
        if(!isValidPassword) return null!;

        var token = tokenService.GenerateToken(user);

        var expiry = DateTime.UtcNow.AddDays(double.Parse(configuration.GetSection("JwtSettings")["ExpiryInDays"]!));

        return new UserLoginDto(token, expiry.ToString(), user.Id.ToString());
    }

    public Task<IEnumerable<UserDto>> GetAllUserAsync()
    {
        var users = userManager.
    }

}
