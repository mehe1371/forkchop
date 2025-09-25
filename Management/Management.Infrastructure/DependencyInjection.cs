using Framework.Infrastructure.Database;
using Management.Application.Abstractions;
using Management.Infrastructure.Database;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Management.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructureServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<IManagementContext, ManagementContext>((options) =>
        {
            string connectionString = builder.Configuration.GetConnectionString("MSSQL")!;
            options.UseSqlServer(connectionString).UseSeeding();
        });
    }
}