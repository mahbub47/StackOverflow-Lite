using Microsoft.Extensions.Configuration;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Features.User.DTOs;
using StackOverflow_Lite.Infrastructure.HttpContextResolver;
using StackOverflow_Lite.Infrastructure.Intrfaces;
using StackOverflow_Lite.Infrastructure.Persistance.Identity;
using StackOverflow_Lite.Infrastructure.Persistance.Identity.Interfaces;

namespace StackOverflow_Lite.Infrastructure.Persistance.Services;

/// <summary>
/// Identity Service class that handles all IdentityUser related operations
/// </summary>
/// <param name="userManager"></param>
/// <param name="tokenService"></param>
/// <param name="configuration"></param>
/// <param name="userResolver"></param>
public class UserService(
    IApplicationUserManager userManager, 
    ITokenService tokenService,
    IConfiguration configuration,
    LoginUserResolver userResolver) : IUserService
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

    public async Task<UserDto> GetloginUserAsync()
    {
        var userId = userResolver.GetLoginUserId();
        if(userId is null) return null!;

        var user = await userManager.FindByIdAsync(userId.ToString()!);
        if(user is null) return null!;

        return new UserDto(user.Id, user.FirstName, user.LastName, user.Email!, user.UserName!);
    }

    public async Task<UserDto> GetUserByIdAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if(user is null) return null!;

        return new UserDto(user.Id, user.FirstName, user.LastName, user.Email!, user.UserName!);
    }

    public async Task<UserDto> GetUserByUsernameAsync(string username)
    {
        var user = await userManager.FindByNameAsync(username);
        if (user is null) return null!;

        return new UserDto(user.Id, user.FirstName, user.LastName, user.Email!, user.UserName!);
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

}
