using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace Orders.Infrastructure.Database;


public class DesignTimeFactory : IDesignTimeDbContextFactory<OrdersContext>
{
    public OrdersContext CreateDbContext(string[] args)
    {
        var connectionString = "Server=.\\SQL2022;Database=Orders;Integrated Security=true;TrustServerCertificate=True;";

        var optionsBuilder = new DbContextOptionsBuilder<OrdersContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new(optionsBuilder.Options);
    }
}