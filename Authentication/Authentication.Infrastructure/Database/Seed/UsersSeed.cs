using Authentication.Domain.Entities;

namespace Authentication.Infrastructure.Database.Seed;

internal class UsersSeed : IEntitySeed
{
    public void Seed(DbContext context)
    {
        if (context.Set<User>().Any())
            return;

        context.Set<User>().AddRange([
            User.Create("admin", "123456", "admin", null, Guid.Parse("0D9D3151-0CDD-4241-880E-AD15E7CBFFA1")).Data
        ]);

        context.SaveChanges();
    }
}