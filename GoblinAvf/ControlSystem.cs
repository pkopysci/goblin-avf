using Crestron.SimplSharp;
using Crestron.SimplSharpPro;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinApplication;
using GoblinConfig;
using GoblinHardware;
using GoblinUi;

namespace GoblinAvf;

public class ControlSystem : CrestronControlSystem
{
    private readonly CrestronTextWriter _consoleWriter = new();
    private ConfigurationService? _configService;

    private IInfrastructureService? _infrastructureService;
    private IApplicationService? _applicationService;
    private IPresentationService? _presentationService;
    
    public ControlSystem() {
        try
        {
            Crestron.SimplSharpPro.CrestronThread.Thread.MaxNumberOfUserThreads = 100;
            CrestronEnvironment.ProgramStatusEventHandler += ControllerProgramEventHandler;
            Console.SetOut(_consoleWriter);
        }
        catch (Exception e)
        {
            ErrorLog.Error($"Error in the constructor: {e}");
        }
    }

    public override void InitializeSystem()
    {
        try
        {
            var startupTask = Task.Run(async () =>
            {
                // wait for Crestron firmware to finish startup
                await Task.Delay(1000).ConfigureAwait(false);
                Logger.Initialize(this, $"{ProgramNumber:00}");
                CrestronConsole.AddNewConsoleCommand(
                    PrintDeviceStatus,
                    "devicestatus",
                    "Print connection status of all devices to the console.",
                    ConsoleAccessLevelEnum.AccessOperator
                );

                await StartupAsync();
            });

            startupTask.ContinueWith(t =>
            {
                if (t.Exception != null) ErrorLog.Error($"Startup task failed: {t.Exception}");
            }, TaskContinuationOptions.OnlyOnFaulted);        }
        catch (Exception e)
        {
            ErrorLog.Error($"Error in InitializeSystem(): {e}");
        }
    }

    private async Task StartupAsync()
    {
        Logger.Notice(LogServiceTypes.ControlSystem, LogDeviceTypes.NotApplicable, "PGM BOOT",
            "GCU Main - Starting up...");

        _configService = new ConfigurationService(ProgramNumber);

        if (!await _configService.LoadConfigAsync())
        {
            Logger.Error(LogServiceTypes.ControlSystem, LogDeviceTypes.NotApplicable, "PGM BOOT",
                "Startup failed.");
            return;
        }

        var domainService = _configService.Domain;
        if (domainService == null)
        {
            Logger.Error(LogServiceTypes.ControlSystem, LogDeviceTypes.NotApplicable, "PGM BOOT",
                "Failed to get domain service from config.");
            return;
        }

        _infrastructureService = InfrastructureServiceFactory.CreateInfrastructureService(domainService, this);
        _applicationService = ApplicationControlFactory.CreateAppService(_infrastructureService, domainService, this);
        if (_applicationService == null)
        {
            Logger.Error(LogServiceTypes.ControlSystem, LogDeviceTypes.NotApplicable, "PGM BOOT",
                "Failed to create application service.");
            return;
        }

        var shutdownHour = domainService.RoomInfo.ShutdownHour is < 0 or > 23 ? 23 : domainService.RoomInfo.ShutdownHour;
        var shutdownMinute = domainService.RoomInfo.ShutdownMinute is < 0 or > 59 ? 0 : domainService.RoomInfo.ShutdownMinute;
        _applicationService.SetAutoShutdownTime(shutdownHour, shutdownMinute);

        _presentationService = PresentationServiceFactory.CreatePresentationService(_applicationService, this);
        _presentationService.Initialize();
        _infrastructureService.ConnectAllDevices();

        Logger.Notice(LogServiceTypes.ControlSystem, LogDeviceTypes.NotApplicable, "PGM BOOT",
            "Startup complete.");
    }

    private void PrintDeviceStatus(string _)
    {
        Console.WriteLine("\n\n\r**********************************\r");
        Console.WriteLine($"Device status for Slot {ProgramNumber:00}\r");
        Console.WriteLine("**********************************\r");
        
        if (_infrastructureService == null)
        {
            Console.WriteLine("System not initialized. Nothing to log.\n\r");
            return;
        }

        Console.WriteLine("-------------------AVRS-----------------------\r");
        foreach (var avr in _infrastructureService.AvSwitchers.GetAllDevices())
        {
            Console.WriteLine($"{avr.Label} ({avr.Id}): Connected = {avr.IsOnline}\r");
        }
        Console.WriteLine("-----------------END AVRS---------------------\r");

        Console.WriteLine("\n\r");
        Console.WriteLine("-----------------DISPLAYS---------------------\r");
        foreach (var display in _infrastructureService.Displays.GetAllDevices())
        {
            Console.WriteLine($"{display.Label} ({display.Id}): Connected = {display.IsOnline}\r");
        }
        Console.WriteLine("---------------END DISPLAYS-------------------\r");

        Console.WriteLine("\n\r");
        Console.WriteLine("-----------------Audio DSP--------------------\r");
        foreach (var dsp in _infrastructureService.Dsps.GetAllDevices())
        {
            Console.WriteLine($"{dsp.Label} ({dsp.Id}): Connected = {dsp.IsOnline}\r");
        }
        Console.WriteLine("---------------END AUDIO DSP-----------------\r");

        var endpoints = _infrastructureService.Endpoints.GetAllDevices();
        if (endpoints.Count > 0)
        {
            Console.WriteLine("\n\r");
            Console.WriteLine("-----------------ENDPOINTS--------------------\r");
            foreach (var endpoint in endpoints)
            {
                Console.WriteLine($"{endpoint.Label} ({endpoint.Id}): Connected = {endpoint.IsOnline}\r");
            }
            Console.WriteLine("---------------END ENDPOINTS------------------\r");
        }

        var cameras = _infrastructureService.CameraDevices.GetAllDevices();
        if (cameras.Count > 0)
        {
            Console.WriteLine("\n\r");
            Console.WriteLine("-----------------CAMERAS--------------------\r");
            foreach (var camera in cameras)
            {
                Console.WriteLine($"{camera.Label} ({camera.Id}): Connected = {camera.IsOnline}\r");
            }
            Console.WriteLine("---------------END CAMERAS------------------\r");
        }

        var ctvs = _infrastructureService.CableBoxes.GetAllDevices();
        if (ctvs.Count > 0)
        {
            Console.WriteLine("\n\r");
            Console.WriteLine("-----------------CABLE BOXES--------------------\r");
            foreach (var ctv in ctvs)
            {
                Console.WriteLine($"{ctv.Label} ({ctv.Id}): Connected = {ctv.IsOnline}\r");
            }
            Console.WriteLine("---------------END CABLE BOXES------------------\r");
        }

        var blurays = _infrastructureService.Blurays.GetAllDevices();
        if (blurays.Count > 0)
        {
            Console.WriteLine("\n\r");
            Console.WriteLine("-----------------BLURAYS--------------------\r");
            foreach (var br in blurays)
            {
                Console.WriteLine($"{br.Label} ({br.Id}): Connected = {br.IsOnline}\r");
            }
            Console.WriteLine("---------------END BLURAYS------------------\r");
        }

        var videoWalls = _infrastructureService.VideoWallDevices.GetAllDevices();
        if (videoWalls.Count > 0)
        {
            Console.WriteLine("\n\r");
            Console.WriteLine("-----------------VIDEO WALLS--------------------\r");
            foreach (var vw in videoWalls)
            {
                Console.WriteLine($"{vw.Label} ({vw.Id}): Connected = {vw.IsOnline}\r");
            }
            Console.WriteLine("---------------END VIDEO WALLS------------------\r");
        }
    }

    private void ControllerProgramEventHandler(eProgramStatusEventType programStatusEventType)
    {
        if (programStatusEventType != eProgramStatusEventType.Stopping) return;
        try
        {
            (_presentationService as IDisposable)?.Dispose();
            _presentationService = null;
            (_applicationService as IDisposable)?.Dispose();
            _applicationService = null;
            (_infrastructureService as IDisposable)?.Dispose();
            _infrastructureService = null;
            _configService?.Dispose();
            _configService = null;
            Logger.Destroy();            
        }
        catch (Exception ex)
        {
            Logger.Error(
                LogServiceTypes.ControlSystem,
                LogDeviceTypes.NotApplicable,
                nameof(ControlSystem),
                $"ControllerProgramEventHandler() - Program exited ungracefully: {ex.Message}");
        }
    }
}