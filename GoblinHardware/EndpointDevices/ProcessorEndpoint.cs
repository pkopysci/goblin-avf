using Crestron.SimplSharp;
using Crestron.SimplSharpPro;
using goblin_tools.GenericEventArgs;
using goblin_tools.IrComs;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using goblin_tools.SerialComs;
using GoblinDomain.Data.EndpointData;

namespace GoblinHardware.EndpointDevices;

/// <summary>
/// Endpoint control wrapper for accessing relay, RS-232, and IR controls on a crestron control
/// processor.
/// </summary>
public class ProcessorEndpoint : BaseDevice.BaseDevice,
    IEndpointDevice,
    IRelayDevice,
    ISerialEndpoint,
    IIrEndpoint,
    ICrestronDevice,
    IDisposable
{
    private CrestronControlSystem? _processor;
    private Endpoint _data = new();
    private readonly Dictionary<int, CTimer> _pulseTimers = new();
    private readonly object _timerLock = new();
    private bool _disposed;


    /// <summary>
    /// Instantiates a new instance of <see cref="ProcessorEndpoint"/>.
    /// </summary>
    public ProcessorEndpoint()
    {
        Manufacturer = "Crestron";
        Model = "Processor";
    }

    /// <summary>
    /// finalizer
    /// </summary>
    ~ProcessorEndpoint()
    {
        Dispose(false);
    }

    /// <inheritdoc/>
    public event EventHandler<GenericDualEventArgs<string, int>>? RelayChanged;

    /// <inheritdoc/>
    public bool IsRegistered { get; private set; }

    /// <inheritdoc/>
    public bool SupportsRelays => _processor?.SupportsRelay ?? false;

    /// <inheritdoc/>
    public bool SupportsRs232 => _processor?.SupportsComPort ?? false;

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc/>
    public void Initialize(Endpoint configData)
    {
        _data = configData;
        Id = _data.Id;
    }

    /// <inheritdoc/>
    public void SetControlSystem(CrestronControlSystem controlSystem)
    {
        _processor = controlSystem;
    }

    /// <inheritdoc/>
    public void Register()
    {
        IsRegistered = false;
        if (_processor == null) return;

        RegisterRelays();
        if (_processor.SupportsIROut && _data.IrPorts.Length > 0)
        {
            _processor.ControllerIROutputSlot.Register();
        }

        IsRegistered = true;
        IsOnline = true;
        NotifyOnlineStatus();
    }

    /// <inheritdoc/>
    public bool? GetCurrentRelayState(int index)
    {
        return ValidateRelayIndex(index) ? _processor?.RelayPorts[(uint)index]?.State : false;
    }

    /// <inheritdoc/>
    public void LatchRelayClosed(int index)
    {
        if (ValidateRelayIndex(index) && CheckRegistered("LatchRelayClosed"))
        {
            _processor?.RelayPorts[(uint)index]?.Close();
        }
    }

    /// <inheritdoc/>
    public void LatchRelayOpen(int index)
    {
        if (ValidateRelayIndex(index) && CheckRegistered("LatchRelayOpen"))
        {
            _processor?.RelayPorts[(uint)index]?.Open();
        }
    }

    /// <inheritdoc/>
    public void PulseRelay(int index, int timeMs)
    {
        if (!ValidateRelayIndex(index) || !CheckRegistered("PulseRelay")) return;
        _processor?.RelayPorts[(uint)index]?.Close();

        lock (_timerLock)
        {
            if (_pulseTimers.TryGetValue(index, out var existing))
            {
                existing.Reset(timeMs);
            }
            else
            {
                _pulseTimers[index] = new CTimer(_ =>
                {
                    _processor?.RelayPorts[(uint)index]?.Open();
                    lock (_timerLock)
                    {
                        if (_pulseTimers.Remove(index, out var t))
                            t.Dispose();
                    }
                }, timeMs);
            }
        }
    }

    /// <inheritdoc/>
    public ISerialPort? GetComPort(int port)
    {
        if (!(_processor?.SupportsComPort ?? false) || port > _processor?.ComPorts.Count || port < 0)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Endpoint,
                Id,
                $"value not within the range of available ports (1-{_processor?.ComPorts.Count})");

            return null;
        }

        var targetPort = _processor?.ComPorts[(uint)port];
        if (targetPort == null)
        {
            return null;
        }
        else
        {
            return new CrestronComPort($"{Id}.{port}", targetPort);
        }
    }

    /// <inheritdoc />
    public IIrPort GetIrPort(int port)
    {
        if (_processor == null || !_processor.SupportsIROut || port < 0 || port > _processor.IROutputPorts.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(port), port,
                $"Value not within the range of available ports (1-{_processor?.IROutputPorts.Count})");
        }

        var targetPort = _processor?.IROutputPorts[(uint)port];
        if (targetPort == null)
        {
            throw new ArgumentException($"ProcessorEndpoint {Id} - Target IR port {port} does not exist.");
        }

        var wrapper = new CrestronIrPort($"{Id}.{port}", targetPort);
        wrapper.Register();
        wrapper.Enable();
        return wrapper;
    }

    private void RelayStateHandler(Relay relay, RelayEventArgs args)
    {
        Logger.Debug(
            LogServiceTypes.Hardware,
            LogDeviceTypes.Endpoint,
            Id,
            $"RelayStateHandler() - {relay.ID}");

        var temp = RelayChanged;
        temp?.Invoke(this, new GenericDualEventArgs<string, int>(Id, (int)relay.ID));
    }

    private void RegisterRelays()
    {
        if (!SupportsRelays) return;
        foreach (var relay in _data.Relays)
        {
            if (relay <= 0 || relay > _processor?.RelayPorts.Count) continue;
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            _processor.RelayPorts[(uint)relay].StateChange += RelayStateHandler;
            _processor.RelayPorts[(uint)relay].Register();
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }
    }

    private bool CheckRegistered(string methodName)
    {
        if (!IsRegistered)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Endpoint,
                Id,
                $"{methodName}() - Device not yet registered.");
        }

        return IsRegistered;
    }

    private bool ValidateRelayIndex(int index)
    {
        if (_data.Relays.Contains(index)) return true;

        Logger.Error(
            LogServiceTypes.Hardware,
            LogDeviceTypes.Endpoint,
            Id,
            $"relay {index} is not registered with this device.");

        return false;
    }

    private void Dispose(bool disposing)
    {
        if (_disposed) return;
        if (disposing)
        {
            lock (_timerLock)
            {
                foreach (var t in _pulseTimers.Values)
                {
                    t.Stop();
                    t.Dispose();
                }
                _pulseTimers.Clear();
            }
        }

        _disposed = true;
    }
}
