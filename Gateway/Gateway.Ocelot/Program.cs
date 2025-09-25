using Ocelot.DependencyInjection;
using Ocelot.Middleware;

namespace Gateway.Ocelot;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Configuration.AddJsonFile("ocelot.json", false, true);
        builder.Services.AddOcelot(builder.Configuration);

        var app = builder.Build();
        await app.UseOcelot();
        await app.RunAsync();
    }
}