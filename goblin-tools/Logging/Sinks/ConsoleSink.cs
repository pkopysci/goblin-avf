using Crestron.SimplSharp;
using Serilog.Core;
using Serilog.Events;

namespace goblin_tools.Logging.Sinks;

/// <summary>
/// Serilog sink for writing errors to a Crestron processor console. This sink also adds 3 user console commands:<br/>
/// 1. setlogfilter [-d|-i|-s]:[tag]<br/>
/// 2. clearlogfilter [-d|-i|-s]:[tag]<br/>
/// 3. clearallfilters<br/>
/// Each command supports the help (?) command (ex: setlogfilter ?).
/// </summary>
internal class ConsoleSink : ILogEventSink
{
    private readonly object _filterLock = new();
    private readonly List<string> _deviceFilters = [];
    private readonly List<string> _idFilters = [];
    private readonly List<string> _serviceFilters = [];
    private string _pgmId = string.Empty;

    public ConsoleSink()
    {
        CrestronConsole.AddNewConsoleCommand(
            SetLogFilter,
            "setlogfilter",
            "setlogfilter [-d|-i|-s]:[tag]\n\r",
            ConsoleAccessLevelEnum.AccessOperator);

        CrestronConsole.AddNewConsoleCommand(
            ClearLogFilter,
            "clearlogfilter",
            "clearlogfilter [-d|-i|-s]:[tag]\n\r",
            ConsoleAccessLevelEnum.AccessOperator);

        CrestronConsole.AddNewConsoleCommand(
            ClearAllFilters,
            "clearallfilters",
            "Remove all assigned filters for the logging output.",
            ConsoleAccessLevelEnum.AccessOperator);
    }

    public void SetLogId(string id) => _pgmId = id;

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
        var messageStr = message?.ToString().Trim('"').Replace("\n", "\r\n") ?? "Unknown\r\n";

        lock (_filterLock)
        {
            if ((_deviceFilters.Count > 0 && !_deviceFilters.Contains(deviceType)) ||
                (_idFilters.Count > 0 && !_idFilters.Contains(idStr)) ||
                (_serviceFilters.Count > 0 && !_serviceFilters.Contains(serviceStr)))
            {
                return;
            }
        }

        var msg = $"[{_pgmId}][{logEvent.Level}] - [{service}][{deviceType}][{id}] - {messageStr}";
        Console.WriteLine(msg);
    }

    /// <summary>
    /// Clear all device, id, and service filtering. Logging will print all events to the console. 
    /// </summary>
    public void ClearAllFilters() => ClearAllFilters(string.Empty);

    /// <summary>
    /// private method uses a discarded argument to satisfy the CrestronConole Action requirements.
    /// </summary>
    /// <param name="_">discarded</param>
    private void ClearAllFilters(string _)
    {
        lock (_filterLock)
        {
            _deviceFilters.Clear();
            _idFilters.Clear();
            _serviceFilters.Clear();

            Console.WriteLine("All log filters cleared.");
        }
    }

    private void AddDeviceFilter(string arg)
    {
        if (string.IsNullOrWhiteSpace(arg))
        {
            Console.WriteLine("Cannot add an empty device type as a log filter.");
            return;
        }

        Console.WriteLine($"filtering log output by device {arg}.");
        lock (_filterLock) { _deviceFilters.Add(arg); }
    }

    private void RemoveDeviceFilter(string arg)
    {
        lock (_filterLock)
        {
            if (!_deviceFilters.Remove(arg))
                Console.WriteLine($"Failed to remove {arg} from device filters.");
        }
    }

    private void AddIdFilter(string arg)
    {
        if (string.IsNullOrWhiteSpace(arg))
        {
            Console.WriteLine("Cannot add an empty device ID as a log filter.");
            return;
        }

        Console.WriteLine($"filtering log output by ID {arg}.");
        lock (_filterLock) { _idFilters.Add(arg); }
    }

    private void RemoveIdFilter(string arg)
    {
        lock (_filterLock)
        {
            if (!_idFilters.Remove(arg))
                Console.WriteLine($"Failed to remove {arg} from ID filters.");
        }
    }

    private void AddServiceFilter(string arg)
    {
        if (string.IsNullOrWhiteSpace(arg))
        {
            Console.WriteLine("Cannot add an empty service as a log filter.");
            return;
        }

        Console.WriteLine($"filtering log output by service {arg}.");
        lock (_filterLock) { _serviceFilters.Add(arg); }
    }

    private void RemoveServiceFilter(string arg)
    {
        lock (_filterLock)
        {
            if (!_serviceFilters.Remove(arg))
                Console.WriteLine($"Failed to remove {arg} from service filters.");
        }
    }

    private void ProcessAddFilterCommand(string command)
    {
        try
        {
            var commandData = command.Split(':');
            if (commandData.Length < 2)
            {
                Console.WriteLine("Invalid format. Expected: -d|-i|-s:value");
                return;
            }

            switch (commandData[0].ToUpper())
            {
                case "-D":
                    AddDeviceFilter(commandData[1]);
                    break;
                case "-I":
                    AddIdFilter(commandData[1]);
                    break;
                case "-S":
                    AddServiceFilter(commandData[1]);
                    break;
            }
        }
        catch (Exception)
        {
            Console.WriteLine($"Unrecognized command data: {command}");
        }
    }

    private void ProcessRemoveFilterCommand(string command)
    {
        try
        {
            var commandData = command.Split(':');
            if (commandData.Length < 2)
            {
                Console.WriteLine("Invalid format. Expected: -d|-i|-s:value");
                return;
            }

            switch (commandData[0].ToUpper())
            {
                case "-D":
                    RemoveDeviceFilter(commandData[1]);
                    break;
                case "-I":
                    RemoveIdFilter(commandData[1]);
                    break;
                case "-S":
                    RemoveServiceFilter(commandData[1]);
                    break;
            }
        }
        catch (Exception)
        {
            Console.WriteLine($"Unrecognized command data: {command}");
        }
    }

    private void SetLogFilter(string arg)
    {
        if (string.IsNullOrWhiteSpace(arg))
        {
            Console.WriteLine("Cannot set an empty filter as a log filter.");
            return;
        }

        if (arg.Equals("?"))
        {
            Console.WriteLine("setlogfilter:[pgmslot] [-d | -i | -s]:[keyword]");
            Console.WriteLine("Log item format is [timestamp][severity] - [service][device][id] - [message]");
            Console.WriteLine("-d = filter by device type\n\r-i = filter by device id\n\r-s = filter by service");
            Console.WriteLine("[keyword] = value of the target subject to filter by");
            Console.WriteLine("Multiple filters can be applied in the same command when separated by a single space.");
            Console.WriteLine("EXAMPLE: setlogfilter -d:Display -d:Avr");
            return;
        }

        var args = arg.Split(' ');
        foreach (var command in args)
        {
            ProcessAddFilterCommand(command);
        }
    }

    private void ClearLogFilter(string arg)
    {
        if (string.IsNullOrWhiteSpace(arg))
        {
            Console.WriteLine("Cannot clear an empty filter.");
            return;
        }

        if (arg.Equals("?"))
        {
            Console.WriteLine("clearlogfilter:[pgmslot] [-d | -i | -s]:[keyword]");
            Console.WriteLine("-d = remove device type filter\n\r-i = remove id filter\n\r-s = remove service filter");
            Console.WriteLine("[keyword] = value of the target subject to remove.");
            Console.WriteLine("Multiple filters can be applied in the same command when separated by a single space.");
            Console.WriteLine("EXAMPLE: clearlogfilter -d:Display -d:Avr");
            return;
        }

        var args = arg.Split(' ');
        foreach (var command in args)
        {
            ProcessRemoveFilterCommand(command);
        }
    }
}