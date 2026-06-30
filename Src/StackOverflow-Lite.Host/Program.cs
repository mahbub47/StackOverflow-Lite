using Microsoft.EntityFrameworkCore;
using StackOverflow_Lite.Application;
using StackOverflow_Lite.Application.Contracts;
using StackOverflow_Lite.Host;
using StackOverflow_Lite.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddInfrastructureServices(builder.Configuration)
    .AddApplicationServices()
    .AddPresentationServices()
    .AddJWTAuthentication(builder.Configuration);


var app = builder.Build();

app.UserPresentationPipeliine();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // Replace with your actual DbContext class name
        var context = services.GetRequiredService<IApplicationDbContext>();

        if (context is DbContext efContext)
        {
            Console.WriteLine("Applying pending database migrations...");
            await efContext.Database.MigrateAsync();
            Console.WriteLine("Database migrations applied successfully!");
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while automatically applying migrations.");
    }
}

app.Run();
