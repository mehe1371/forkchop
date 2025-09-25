using Microsoft.AspNetCore.Routing;
using System.Reflection;

namespace Framework.Infrastructure.Api;

public static class MapEndpoints
{
    public static void MapApiEndpoints(this IEndpointRouteBuilder builder)
    {
        var endpointTypes = Assembly.GetCallingAssembly()
            .GetTypes()
            .Where(t => typeof(IEndpointModule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .ToList();

        foreach (var type in endpointTypes)
        {
            var endpoint = (IEndpointModule)Activator.CreateInstance(type)!;
            endpoint.MapEndpoints(builder);
        }
    }
}

public interface IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder builder);
}