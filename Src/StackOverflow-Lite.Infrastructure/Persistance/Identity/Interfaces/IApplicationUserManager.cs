using Microsoft.AspNetCore.Identity;

namespace StackOverflow_Lite.Infrastructure.Persistance.Identity.Interfaces;

/// <summary>
/// Interface for decaoupling usermanager from the infrastructure layer by DIP
/// </summary>
public interface IApplicationUserManager
{
    Task<ApplicationUser?> FindByEmailAsync(string email);
    Task<ApplicationUser?> FindByIdAsync(string id);
    Task<ApplicationUser?> FindByNameAsync(string userName);
    Task<bool> CheckPasswordAsync(ApplicationUser user, string password);
    Task<IdentityResult> CreateAsync(ApplicationUser user, string password);
    Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role);
    Task<IList<string>> GetRolesAsync(ApplicationUser user);
    Task<IdentityResult> UpdateAsync(ApplicationUser user);
    Task<IdentityResult> ChangePasswordAsync(ApplicationUser user, string currentPassword, string newPassword);
    Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user);
}
