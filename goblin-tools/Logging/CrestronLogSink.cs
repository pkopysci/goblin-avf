using Crestron.SimplSharp;
using Serilog;
using Serilog.Configuration;
using Serilog.Core;
using Serilog.Events;

namespace goblin_tools.Logging;

/// <summary>
/// Serilog sink for writing errors to the Crestron ErrorLog on appliance control systems.
/// </summary>
public class CrestronLogSink(string programId) : ILogEventSink
{
    /// <inheritdoc/>
    public void Emit(LogEvent logEvent)
    {
        logEvent.Properties.TryGetValue("device", out var device);
        logEvent.Properties.TryGetValue("id", out var id);
        logEvent.Properties.TryGetValue("service", out var service);
        logEvent.Properties.TryGetValue("message", out var message);

        var deviceType = device?.ToString().Trim('"') ?? "Unknown";
        var idStr = id?.ToString().Trim('"') ?? "Unknown";
        var serviceStr = service?.ToString().Trim('"') ?? "Unknown";
        var messageStr = message?.ToString().Trim('"').Replace("\n", "\r\n") ?? string.Empty;

        var msg = $"[{programId}][{logEvent.Level}] - [{serviceStr}][{deviceType}][{idStr}] - {messageStr}";
        ErrorLog.Error(msg);
    }
}

/// <summary>
/// Extension method for easily adding a CrestronLogSink to a Serilog configuration
/// </summary>
public static class CrestronLogSinkExtensions
{
    /// <summary>
    /// Allows easily adding the sink to the configuration while providing the program identifier.
    /// </summary>
    public static LoggerConfiguration CrestronLogSink(this LoggerSinkConfiguration loggerSinkConfiguration,
        string programId)
    {
        return loggerSinkConfiguration.Sink(
            new CrestronLogSink(programId),
            restrictedToMinimumLevel: LogEventLevel.Warning);
    }
}