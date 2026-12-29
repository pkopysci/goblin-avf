using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using Crestron.SimplSharpPro;

namespace goblin_tools.IrComs;

/// <summary>
/// Abstraction wrapper class for the Crestron IROutputPort/>.
/// </summary>
public class CrestronIrPort(string id, IROutputPort port) : IIrPort
{
    private object _lock = new();

    /// <inheritdoc />
    public event EventHandler? EnableStatusChanged;

    /// <inheritdoc />
    public bool IsRegistered { get; private set; }

    /// <inheritdoc />
    public string Id { get; } = id;

    /// <inheritdoc />
    public bool IsEnabled { get; private set; }

    /// <inheritdoc />
    public void Enable()
    {
        IsEnabled = true;
        EnableStatusChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    public void Disable()
    {
        IsEnabled = false;
        EnableStatusChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    public void Send(string command, int pulseLength)
    {
        Logger.Debug(
            LogServiceTypes.Common,
            LogDeviceTypes.Endpoint,
            Id,
            $"Send({command}, {pulseLength}) - port: {port.ID}, Enabled: {IsEnabled}, Registered: {IsRegistered}");

        if (pulseLength < 0)
        {
            Logger.Warn(LogServiceTypes.Common, LogDeviceTypes.Endpoint, Id, $"value for {nameof(pulseLength)} is < 0. Clamping to 0.");
            pulseLength = 0;
        }
        else if (pulseLength > ushort.MaxValue)
        {
            Logger.Warn(LogServiceTypes.Common, LogDeviceTypes.Endpoint, Id, $"value for {nameof(pulseLength)} is > ${ushort.MaxValue}. Clamping to {ushort.MaxValue}.");
            pulseLength = ushort.MaxValue;
        }

        lock(_lock)
        {
            if (IsRegistered && IsEnabled) port.PressAndRelease(command, (ushort)pulseLength);
        }
    }

    /// <inheritdoc />
    public void Register()
    {
        // Crestron IR ports don't require registration, this is done on the controller (endpoint).
        IsRegistered = true;
    }

    /// <inheritdoc />
    public void LoadIrDriver(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            Logger.Error(LogServiceTypes.Common, LogDeviceTypes.NotApplicable, "CrestronIrPort", "LoadIrDriver() - filePath cannot be null or empty. Driver not loaded.");
            return;
        }

        port.LoadIRDriver(filePath);
    }
}