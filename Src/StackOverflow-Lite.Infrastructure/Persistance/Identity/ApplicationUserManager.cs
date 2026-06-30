using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackOverflow_Lite.Infrastructure.Persistance.Identity.Interfaces;

namespace StackOverflow_Lite.Infrastructure.Persistance.Identity;

/// <summary>
/// Class that contains actual usermanager
/// </summary>
public class ApplicationUserManager : UserManager<ApplicationUser>, IApplicationUserManager
{
    public ApplicationUserManager(
       IUserStore<ApplicationUser> store,
       IOptions<IdentityOptions> optionsAccessor,
       IPasswordHasher<ApplicationUser> passwordHasher,
       IEnumerable<IUserValidator<ApplicationUser>> userValidators,
       IEnumerable<IPasswordValidator<ApplicationUser>> passwordValidators,
       ILookupNormalizer keyNormalizer,
       IdentityErrorDescriber errors,
       IServiceProvider services,
       ILogger<UserManager<ApplicationUser>> logger)
       : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
    {
    }
}
