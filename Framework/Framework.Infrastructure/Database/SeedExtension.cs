using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Framework.Infrastructure.Database;

public static class SeedExtension
{
    public static DbContextOptionsBuilder UseSeeding(this DbContextOptionsBuilder builder)
    {
        var seedTypes = Assembly.GetCallingAssembly()
            .GetTypes()
            .Where(t => typeof(IEntitySeed).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .ToList();

        return builder.UseSeeding((context, _) =>
        {
            foreach (var type in seedTypes)
            {
                var endpoint = (IEntitySeed)Activator.CreateInstance(type)!;
                endpoint.Seed(context);
            }
        });
    }
}