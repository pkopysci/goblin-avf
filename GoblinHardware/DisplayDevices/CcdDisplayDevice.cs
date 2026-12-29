using Crestron.RAD.Common;
using Crestron.RAD.Common.Enums;
using Crestron.RAD.Common.Interfaces;
using Crestron.SimplSharp;
using goblin_tools.GenericEventArgs;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data.DisplayData;
using GoblinHardware.Routable;

namespace GoblinHardware.DisplayDevices;

/// <summary>
/// Display control object that uses a Crestron certified driver for control.
/// </summary>
/// <remarks>
/// Creates a new instance of <see cref="CcdDisplayDevice"/>.
/// </remarks>
/// <param name="driver">The Crestron Certified Driver object for controlling the device.</param>
/// <param name="config">The device config data that was created during boot.</param>
public class CcdDisplayDevice(IBasicVideoDisplay driver, Display config) : BaseDevice.BaseDevice, IDisplayDevice, IVideoRoutable, IDisposable
{
    private static readonly Dictionary<uint, VideoConnections> Inputs = new Dictionary<uint, VideoConnections>()
    {
        { 1, VideoConnections.Hdmi1 },
        { 2, VideoConnections.Hdmi2 },
        { 3, VideoConnections.Hdmi3 },
        { 4, VideoConnections.Hdmi4 },
        { 5, VideoConnections.Hdmi5 },
        { 6, VideoConnections.Hdmi6 },
        { 7, VideoConnections.DisplayPort1 },
        { 8, VideoConnections.DisplayPort2 },
        { 9, VideoConnections.Vga1 },
    };

    private const int OfflineTimeout = 15000;

    private readonly IBasicVideoDisplay driver = driver;
    private readonly Display config = config;
    private CTimer? offlineTimer;
    private bool disposed;

    /// <inheritdoc />
    ~CcdDisplayDevice()
    {
        Dispose(false);
    }

    /// <inheritdoc/>
    public event EventHandler<GenericSingleEventArgs<string>>? PowerChanged;

    /// <inheritdoc/>
    public event EventHandler<GenericSingleEventArgs<string>>? VideoBlankChanged;

    /// <inheritdoc/>
    public event EventHandler<GenericSingleEventArgs<string>>? VideoFreezeChanged;

    /// <inheritdoc/>
    public event EventHandler<GenericSingleEventArgs<string>>? HoursUsedChanged;

    /// <inheritdoc/>
    public event EventHandler<GenericDualEventArgs<string, uint>>? VideoRouteChanged;

    /// <inheritdoc/>
    public bool PowerState => driver.PowerIsOn;

    /// <inheritdoc/>
    public bool BlankState => driver.VideoMuteIsOn;

    /// <inheritdoc/>
    public bool SupportsFreeze => !string.IsNullOrEmpty(config.CustomCommands.FreezeOnRx);

    /// <inheritdoc/>
    public bool FreezeState { get; private set; } = false;

    /// <inheritdoc/>
    public uint HoursUsed => driver.LampHours.Count > 0 ? driver.LampHours[0] : 0;

    /// <inheritdoc/>
    public bool EnableReconnect { get; set; }

    /// <inheritdoc/>
    public void PowerOn()
    {
        if (!driver.Connected)
        {
            Logger.Warn(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Display,
                Id,
                "Sending power on command while disconnected.");
        }

        driver.PowerOn();
    }

    /// <inheritdoc/>
    public void PowerOff()
    {
        if (!driver.Connected)
        {
            Logger.Warn(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Display,
                Id,
                "Sending power off command while disconnected.");
        }

        driver.PowerOff();
    }

    /// <inheritdoc/>
    public void VideoBlankOn()
    {
        if (!driver.Connected)
        {
            Logger.Warn(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Display,
                Id,
                "Sending video blank command while disconnected.");
        }

        driver.VideoMuteOn();
    }

    /// <inheritdoc/>
    public void VideoBlankOff()
    {
        if (!driver.Connected)
        {
            Logger.Warn(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Display,
                Id,
                "Sending video blank command while disconnected.");
        }

        driver.VideoMuteOff();
    }

    /// <inheritdoc/>
    public void FreezeOn()
    {
        if (!driver.Connected)
        {
            Logger.Warn(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Display,
                Id,
                "Sending video freeze on command while disconnected.");
        }

        driver.SendCustomCommand(config.CustomCommands.FreezeOnTx);
        FreezeState = true;
        NotifyEvent(VideoFreezeChanged);
    }

    /// <inheritdoc/>
    public void FreezeOff()
    {
        if (!driver.Connected)
        {
            Logger.Warn(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Display,
                Id,
                "Sending video freeze off command while disconnected.");
        }

        driver.SendCustomCommand(config.CustomCommands.FreezeOffTx);
        FreezeState = false;
        NotifyEvent(VideoFreezeChanged);
    }

    /// <inheritdoc/>
    public void EnablePolling()
    {
    }

    /// <inheritdoc/>
    public void DisablePolling()
    {
    }

    /// <inheritdoc/>
    public void Initialize(string host, int port, string label, string id)
    {
        Label = label;
        Id = id;
        SubscribeToEvents();
    }

    /// <inheritdoc/>
    public override void Connect()
    {
        driver.Connect();
    }

    /// <inheritdoc/>
    public override void Disconnect()
    {
        driver.Disconnect();
    }

    /// <inheritdoc/>
    public uint GetCurrentVideoSource(uint output)
    {
        foreach (var kvp in Inputs)
        {
            if (kvp.Value == driver.InputSource.InputType)
            {
                return kvp.Key;
            }
        }

        Logger.Error(
            LogServiceTypes.Hardware,
            LogDeviceTypes.Display,
            Id,
            $"GetCurrentVideoSource({output}) - Could not find a supported input.");

        return 0;
    }

    /// <inheritdoc/>
    public void RouteVideo(uint source, uint output)
    {
        if (Inputs.TryGetValue(source, out var input))
        {
            Logger.Debug(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Display,
                Id,
                $"RouteVideo({source}, {output}) - found = {input}");

            driver.SetInputSource(input);
        }
        else
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Display,
                Id,
                $"RouteVideo({source}, {output}) - Could not find a matching source.");
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// This is not supported by CCD devices.
    /// </summary>
    public void ClearVideoRoute(uint output)
    {
    }

    private void SubscribeToEvents()
    {
        Logger.Notice(
            LogServiceTypes.Hardware,
            LogDeviceTypes.Display,
            Id,
            "Subscribing to events...");
        driver.StateChangeEvent += StateChangeHandler;
    }

    private void StateChangeHandler(DisplayStateObjects arg1, IBasicVideoDisplay arg2, byte arg3)
    {
        switch (arg1)
        {
            case DisplayStateObjects.Power:
                NotifyEvent(PowerChanged);
                break;

            case DisplayStateObjects.Connection:
                IsOnline = driver.Connected;
                if (IsOnline)
                {
                    NotifyOnlineStatus();
                }
                else
                {
                    StartOfflineTimer();
                }

                break;

            case DisplayStateObjects.LampHours:
                NotifyEvent(HoursUsedChanged);
                break;

            case DisplayStateObjects.VideoMute:
                NotifyEvent(VideoBlankChanged);
                break;

            case DisplayStateObjects.Authentication:
                Logger.Warn(
                    LogServiceTypes.Hardware,
                    LogDeviceTypes.Display,
                    Id,
                    "Authentication event received.");
                break;

            case DisplayStateObjects.Input:
                ReportNewInput(driver.InputSource);
                break;
        }
    }

    private void ReportNewInput(InputDetail source)
    {
        foreach (var kvp in Inputs)
        {
            if (kvp.Value != source.InputType) continue;
            var temp = VideoRouteChanged;
            temp?.Invoke(this, new GenericDualEventArgs<string, uint>(Id, kvp.Key));
            break;
        }
    }

    private void NotifyEvent(EventHandler<GenericSingleEventArgs<string>>? handler)
    {
        handler?.Invoke(this, new GenericSingleEventArgs<string>(Id));
    }

    private void StartOfflineTimer()
    {
        if (offlineTimer == null)
        {
            offlineTimer = new CTimer(OfflineTimerTriggered, OfflineTimeout);
        }
        else
        {
            offlineTimer.Reset(OfflineTimeout);
        }
    }

    private void OfflineTimerTriggered(object? obj)
    {
        IsOnline = driver.Connected;
        if (!IsOnline)
        {
            NotifyOnlineStatus();
        }
    }

    private void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
            if (offlineTimer != null)
            {
                offlineTimer.Stop();
                offlineTimer.Dispose();
                offlineTimer = null;
            }

            driver.StateChangeEvent -= StateChangeHandler;
            driver.Disconnect();
            driver.Dispose();
        }

        disposed = true;
    }
}
