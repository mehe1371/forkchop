using Microsoft.EntityFrameworkCore;
using Orders.Application.Abstractions;
using Orders.Domain.Entities;
using System.Reflection;

namespace Orders.Infrastructure.Database;

public class OrdersContext(DbContextOptions options) : DbContext(options), IOrdersContext
{
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Floor> Floors { get; set; }
    public DbSet<Menu> Menus { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Staff> Staff { get; set; }
    public DbSet<Table> Tables { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}