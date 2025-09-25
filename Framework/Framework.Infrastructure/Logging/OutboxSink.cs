using Framework.Infrastructure.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Serilog;
using Serilog.Configuration;
using Serilog.Core;
using Serilog.Events;

namespace Framework.Infrastructure.Logging;

public class OutboxSink<TContext>(IServiceProvider serviceProvider) : ILogEventSink
    where TContext : DbContext
{
    public async void Emit(LogEvent logEvent)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            var payload = JsonConvert.SerializeObject(logEvent);
            var service = Environment.GetEnvironmentVariable("SERVICE_NAME")!;
            var target = Environment.GetEnvironmentVariable("ERROR_REPORT_TARGET")!;

            var @event = new ErrorReportEvent(service, payload);

            var db = scope.ServiceProvider.GetRequiredService<TContext>();

            await db.Set<OutboxEvent>()
                .AddAsync(new OutboxEvent(@event, target));

            await db.SaveChangesAsync();
        }
    }
}

public static class OutboxSinkExtensions
{
    public static LoggerConfiguration OutboxSink<TContext>(this LoggerSinkConfiguration loggerConfiguration, IServiceProvider serviceProvider)
    where TContext : DbContext => loggerConfiguration.Sink(new OutboxSink<TContext>(serviceProvider));
}