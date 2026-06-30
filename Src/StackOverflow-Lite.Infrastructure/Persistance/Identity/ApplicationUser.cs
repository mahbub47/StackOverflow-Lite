using Microsoft.AspNetCore.Identity;

namespace StackOverflow_Lite.Infrastructure.Persistance.Identity;

/// <summary>
/// ApplicationUser class represents the user entity for the application, inheriting from IdentityUser with a Guid as the primary key type.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
