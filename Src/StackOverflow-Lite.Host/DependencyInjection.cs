using LogiSphere.Host.OpenApi;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using StackOverflow_Lite.Application.Contracts;
using System.Reflection;

namespace StackOverflow_Lite.Host;

/// <summary>
/// Separating DI registration for the presentation layer from the program.cs file
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddPresentationServices(this IServiceCollection Services)
    {
        Services.AddControllers();

        Services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
        });

        Services.AddSwaggerGen(options =>
        {
            var xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFileName);

            if (File.Exists(xmlPath) && new FileInfo(xmlPath).Length > 0)
            {
                options.IncludeXmlComments(xmlPath);
            }

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = [],
            });

            options.SwaggerDoc("v1", new OpenApiInfo { Title = "My Secure API", Version = "v1" });
        });

        return Services;
    }

    public static WebApplication UserPresentationPipeliine(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();

            app.UseSwagger();

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", "My API v1");
            });
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();

        app.UseAuthorization();

        app.MapControllers();

        return app;
    }
}
