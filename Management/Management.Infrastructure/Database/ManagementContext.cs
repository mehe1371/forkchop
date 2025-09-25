using Management.Application.Abstractions;
using Management.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Management.Infrastructure.Database;

public class ManagementContext(DbContextOptions options) : DbContext(options), IManagementContext
{
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Floor> Floors { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Staff> Staff { get; set; }
    public DbSet<Table> Tables { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}