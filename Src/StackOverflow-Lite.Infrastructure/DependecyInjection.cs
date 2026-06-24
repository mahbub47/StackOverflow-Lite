using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Infrastructure.Persistance;
using StackOverflow_Lite.Infrastructure.Persistance.Identity;
using StackOverflow_Lite.Infrastructure.Persistance.Identity.Interfaces;
using StackOverflow_Lite.Infrastructure.Persistance.Services;

namespace StackOverflow_Lite.Infrastructure;

/// <summary>
/// Dependency injection configuration for the StackOverflow_Lite.Infrastructure project, 
/// providing an extension method to register infrastructure services with the application's service collection.
/// </summary>
public static class DependecyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IApplicationUserManager, ApplicationUserManager>();

        services.AddScoped<IUserService, UserService>();

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        return services;
    }
}
