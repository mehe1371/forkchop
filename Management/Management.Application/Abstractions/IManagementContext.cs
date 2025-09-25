using Management.Domain.Entities;

namespace Management.Application.Abstractions;

public interface IManagementContext
{
    DbSet<Branch> Branches { get; set; }
    DbSet<Floor> Floors { get; set; }
    DbSet<Order> Orders { get; set; }
    DbSet<Staff> Staff { get; set; }
    DbSet<Table> Tables { get; set; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}