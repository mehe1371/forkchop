using Microsoft.EntityFrameworkCore;

namespace Framework.Infrastructure.Database;

public interface IEntitySeed
{
    void Seed(DbContext context);
}