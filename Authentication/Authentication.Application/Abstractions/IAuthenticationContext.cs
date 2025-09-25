using Microsoft.EntityFrameworkCore;

namespace Authentication.Application.Abstractions;

public interface IAuthenticationContext
{
    DbSet<User> Users { get; }
    DbSet<Session> Sessions { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}