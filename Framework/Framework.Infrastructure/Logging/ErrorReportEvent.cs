
namespace Framework.Infrastructure.Logging;

public record ErrorReportEvent(
    string service,
    string payload
);