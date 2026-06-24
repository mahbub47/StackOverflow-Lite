using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Application.Features.User.DTOs;
using StackOverflow_Lite.Infrastructure.Persistance.Identity;
using StackOverflow_Lite.Infrastructure.Persistance.Identity.Interfaces;

namespace StackOverflow_Lite.Infrastructure.Persistance.Services;

public class UserService(IApplicationUserManager userManager) : IUserService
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
}
