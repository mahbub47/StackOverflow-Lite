using StackOverflow_Lite.Application;
using StackOverflow_Lite.Host;
using StackOverflow_Lite.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddInfrastructureServices(builder.Configuration)
    .AddApplicationServices()
    .AddPresentationServices()
    .AddJWTAuthentication(builder.Configuration);


var app = builder.Build();

app.UserPresentationPipeliine()
    .Run();
