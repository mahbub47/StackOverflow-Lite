using StackOverflow_Lite.Application.Features.User.DTOs;

namespace StackOverflow_Lite.Application.Contracts;

/// <summary>
/// This inter face define contact for the Identity User Service that provide user CRUD operation.
/// </summary>
public interface IUserService
{
    Task<UserDto> FindUserByEmailAsync(string email);
    Task<UserDto> CreateUserAsync(
        string firstName,
        string lastName,
        string userName,
        string email,
        string password);

    Task<UserLoginDto> UserLoginAsync(string email, string password);

    Task<UserDto> GetloginUserAsync();
    Task<UserDto> GetUserByIdAsync(string id);
    Task<UserDto> GetUserByUsernameAsync(string username);
}
