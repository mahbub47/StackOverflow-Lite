using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Infrastructure.Dapper;
using StackOverflow_Lite.Infrastructure.HttpContextResolver;
using StackOverflow_Lite.Infrastructure.Intrfaces;
using StackOverflow_Lite.Infrastructure.Jwt;
using StackOverflow_Lite.Infrastructure.JWT.Configure;
using StackOverflow_Lite.Infrastructure.Persistance;
using StackOverflow_Lite.Infrastructure.Persistance.Identity;
using StackOverflow_Lite.Infrastructure.Persistance.Identity.Interfaces;
using StackOverflow_Lite.Infrastructure.Persistance.Services;
using System.Text;

namespace StackOverflow_Lite.Infrastructure;

/// <summary>
/// Dependency injection configuration for the StackOverflow_Lite.Infrastructure project, 
/// providing an extension method to register infrastructure services with the application's service collection.
/// </summary>
public static class DependecyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();

        services.AddScoped<LoginUserResolver>();

        services.AddScoped<IApplicationUserManager, ApplicationUserManager>();

        services.AddScoped<ITokenService, JwtTokenService>();

        services.AddScoped<IUserService, UserService>();

        services.AddDbContext<IApplicationDbContext,ApplicationDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddTransient<ISqlConnectionFactory, SqlConnectionFactory>();

        return services;
    }

    public static IServiceCollection AddJWTAuthentication(this IServiceCollection services, IConfiguration config)
    {
        var settings = new JwtSettings();
        config.GetSection("JwtSettings").Bind(settings);
        services.AddSingleton<JwtSettings>(settings);

        var key = Encoding.UTF8.GetBytes(settings.Secret);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = true;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),

                ValidateIssuer = true,
                ValidIssuer = settings.Issuer,

                ValidateAudience = true,
                ValidAudience = settings.Audience,

                ValidateLifetime = true
            };
        });

        services.AddAuthorization();

        return services;
    }
}
