using Microsoft.Extensions.DependencyInjection;
using StackOverflow_Lite.Application.Core.Behaviors;
using FluentValidation;
using MediatR;

namespace StackOverflow_Lite.Application;

/// <summary>
/// This class separate the DI registration from the HOST project and register all the necessary services for the Application layer
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
            configuration.AddBehavior(typeof(IPipelineBehavior<,>),typeof(TransactionBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
