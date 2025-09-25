using Microsoft.EntityFrameworkCore.Design;

namespace Authentication.Infrastructure.Database;
public class DesignTimeFactory : IDesignTimeDbContextFactory<AuthenticationContext>
{
    public AuthenticationContext CreateDbContext(string[] args)
    {
        var connectionString = "Server=.\\SQL2022;Database=Authentication;Integrated Security=true;TrustServerCertificate=True;";

        var optionsBuilder = new DbContextOptionsBuilder<AuthenticationContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new(optionsBuilder.Options);
    }
}