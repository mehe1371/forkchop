using Framework.Infrastructure.Database;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Orders.Application.Abstractions;
using Orders.Infrastructure.Database;

namespace Orders.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructureServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<IOrdersContext, OrdersContext>((options) =>
        {
            string connectionString = builder.Configuration.GetConnectionString("MSSQL")!;
            options.UseSqlServer(connectionString).UseSeeding();
        });
    }
}