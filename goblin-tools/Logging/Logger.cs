using Crestron.SimplSharp;
using Crestron.SimplSharpPro;
using goblin_tools.FileOps;
using goblin_tools.Logging.LoggingTypes;
using goblin_tools.Logging.Sinks;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting.Json;

namespace goblin_tools.Logging
{
    /// <summary>
    /// Logging system for writing messages to the control system error long and console output.
    /// </summary>
    public static class Logger
    {
        private static readonly LoggingLevelSwitch LevelSwitch = new();
        private static readonly ConsoleSink ConsoleSink = new();
        private static readonly object _lock = new();
        private static string _programId = string.Empty;

        /// <summary>
        /// True = logging has been enabled and configured.
        /// </summary>
        public static bool IsInitialized { get; private set; }

        /// <summary>
        /// Trigger internal logging system setup and assign the program ID information.
        /// </summary>
        /// <param name="controlSystem">The entry point into the control system program.</param>
        /// <param name="programId">a unique program identifier that will be included in each log statement. Set to controlSystem.ProgramNumber if not provided.</param>
        public static void Initialize(CrestronControlSystem controlSystem, string programId = "")
        {
            if (IsInitialized)
            {
                CrestronConsole.RemoveConsoleCommand("setdebug");
                Log.CloseAndFlush();
            }

            IsInitialized = false;
            CrestronConsole.AddNewConsoleCommand(SetDebug, "setdebug", "ON | OFF",
                ConsoleAccessLevelEnum.AccessOperator);
            _programId = string.IsNullOrWhiteSpace(programId) ? $"{controlSystem.ProgramNumber:D2}" : programId;
            ConsoleSink.SetLogId(_programId);

            lock (_lock)
            {
                try
                {
                    var userDir = DirectoryHelper.GetUserFolder();

#if DEBUG
                    EnableDebug();
#else
                    LevelSwitch.MinimumLevel = LogEventLevel.Information;
#endif


                    Log.Logger = new LoggerConfiguration()
                        .MinimumLevel.ControlledBy(LevelSwitch)
                        .WriteTo.Sink(ConsoleSink)
                        .WriteTo.CrestronLogSink(programId: _programId)
                        .WriteTo.File(
                            path: $"{userDir}/logging/pgm-{_programId}/PGM-{_programId}-log.txt",
                            rollOnFileSizeLimit: true,
                            rollingInterval: RollingInterval.Infinite,
                            retainedFileCountLimit: 2,
                            fileSizeLimitBytes: 5L * 1024 * 1024, // 5Mb
                            buffered: false,
                            formatter: new JsonFormatter()
                        )
                        .CreateLogger();

                    IsInitialized = true;
                }
                catch (Exception ex)
                {
                    ErrorLog.Error($"Logger.Initialize() - Error encountered while initializing logging: {ex}");
                }
            }
        }

        /// <summary>
        /// Lowers the logging level to debug and enables more verbose logging to all sinks.
        /// </summary>
        public static void EnableDebug()
        {
            LevelSwitch.MinimumLevel = LogEventLevel.Debug;
            Console.WriteLine($"|PGM {_programId}| debug on.");
        }

        /// <summary>
        /// Sets the logging level back to a minimum of Warn for all sinks.
        /// </summary>
        public static void DisableDebug()
        {
            LevelSwitch.MinimumLevel = LogEventLevel.Information;
            Console.WriteLine($"debug off.");
        }

        /// <summary>
        /// Closes and flushes internal logging mechanisms. All sets IsInitialized to false.
        /// </summary>
        public static void Destroy()
        {
            if (!IsInitialized) return;
            Log.CloseAndFlush();
            CrestronConsole.RemoveConsoleCommand("setdebug");
            IsInitialized = false;
        }

        /// <summary>
        /// Write a simple error message to all sinks in the logging system.
        /// </summary>
        public static void Error(LogServiceTypes service, LogDeviceTypes device, string id, string message)
        {
            Log.Logger.Error("[{service}][{device}][{id}][{message}]", service, device, id, message);
        }

        /// <summary>
        /// Writes an exception to all sinks. This writes both the exception message and stack trace.
        /// </summary>
        public static void Error(
            LogServiceTypes service,
            LogDeviceTypes device,
            string id,
            Exception exception)
        {
            Log.Logger.Error(exception, "[{service}][{device}][{id}][{message}]", service, device, id, exception.Message);
        }

        /// <summary>
        /// Writes a simple warning message to all logging sinks.
        /// </summary>
        public static void Warn(LogServiceTypes service,
            LogDeviceTypes device,
            string id,
            string message)
        {
            Log.Logger.Warning("[{service}][{device}][{id}][{message}]", service, device, id, message);
        }

        /// <summary>
        /// Writes a simple notice message to all logging sinks.
        /// </summary>
        public static void Notice(
            LogServiceTypes service,
            LogDeviceTypes device,
            string id,
            string message)
        {
            Log.Logger.Information("[{service}][{device}][{id}][{message}]", service, device, id, message);
        }

        /// <summary>
        /// Writes a simple debug message to all logging sinks. This will only be written if debug is enabled either form
        /// the CLI or by calling SetDebugOn().
        /// </summary>
        public static void Debug(
            LogServiceTypes service,
            LogDeviceTypes device,
            string id,
            string message)
        {
            Log.Logger.Debug("[{service}][{device}][{id}][{message}]", service, device, id, message);
        }

        private static void SetDebug(string arg)
        {
            switch (arg.ToUpper())
            {
                case "ON":
                    LevelSwitch.MinimumLevel = LogEventLevel.Debug;
                    break;
                case "OFF":
                    LevelSwitch.MinimumLevel = LogEventLevel.Warning;
                    ConsoleSink.ClearAllFilters();
                    break;
                default:
                    Console.WriteLine($"Unrecognized command: {arg}");
                    break;
            }

            var state = LevelSwitch.MinimumLevel == LogEventLevel.Debug ? "on" : "off";
            Console.WriteLine($"debug {state}.");
        }
    }
}