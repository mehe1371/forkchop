using Authentication.Application.Abstractions;
using Authentication.Domain.Entities;
using Framework.Infrastructure.Events;
using System.Reflection;

namespace Authentication.Infrastructure.Database;

public class AuthenticationContext(DbContextOptions options) : DbContext(options), IAuthenticationContext, IOutboxContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<OutboxEvent> Outbox { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        builder.ApplyConfigurationsFromAssembly(typeof(OutboxEntityConfigurations).Assembly);
    }
}