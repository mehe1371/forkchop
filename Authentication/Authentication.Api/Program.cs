using Authentication.Application;
using Authentication.Infrastructure;
using Authentication.Infrastructure.Database;

namespace Authentication.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.AddApiServices();
        builder.AddInfrastructureServices();
        builder.AddApplicationServices();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", "OpenAPI V1");
            });
        }

        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AuthenticationContext>();
            context.Database.EnsureCreated();
        }

        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseExceptionHandler();
        app.MapApiEndpoints();

        app.Run();
    }
}