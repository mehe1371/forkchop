using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace Management.Infrastructure.Database;

public class DesignTimeFactory : IDesignTimeDbContextFactory<ManagementContext>
{
    public ManagementContext CreateDbContext(string[] args)
    {
        var connectionString = "Server=.\\SQL2022;Database=Management;Integrated Security=true;TrustServerCertificate=True;";

        var optionsBuilder = new DbContextOptionsBuilder<ManagementContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new(optionsBuilder.Options);
    }
}