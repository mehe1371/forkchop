using Orders.Domain.Entities;

namespace Orders.Application.Abstractions;

public interface IOrdersContext
{
    DbSet<Branch> Branches { get; }
    DbSet<Floor> Floors { get; }
    DbSet<Menu> Menus { get; }
    DbSet<Order> Orders { get; }
    DbSet<Staff> Staff { get; }
    DbSet<Table> Tables { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}