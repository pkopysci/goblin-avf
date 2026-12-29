using System.Text;
using Crestron.SimplSharpPro;
using goblin_tools.GenericEventArgs;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;

namespace goblin_tools.SerialComs;

/// <summary>
/// Abstraction wrapper class for the <see cref="ComPort"/>.
/// </summary>
public class CrestronComPort(string id, ComPort comPort) : ISerialPort
{
    private bool _enabled;
    private ComPort.eComBaudRates _baudRate;
    private ComPort.eComDataBits _dataBits;
    private ComPort.eComParityType _parity;
    private ComPort.eComStopBits _stopBits;
    private ComPort.eComProtocolType _protocolType;
    private ComPort.eComHardwareHandshakeType _hardwareHandshake;
    private ComPort.eComSoftwareHandshakeType _softwareHandshake;
    private bool _reportCtsChanges;
    private bool _comSpecSet;

    /// <inheritdoc />
    public event EventHandler<GenericSingleEventArgs<string>>? StringDataReceived;

    /// <inheritdoc />
    public event EventHandler<GenericSingleEventArgs<byte[]>>? ByteDataReceived;

    /// <inheritdoc />
    public event EventHandler? EnableStatusChanged;

    /// <inheritdoc />
    public bool IsEnabled => _enabled && comPort.Registered;

    /// <inheritdoc />
    public string Id => id;

    /// <inheritdoc />
    public void SetComSpec(string protocol, int baudRate, int dataBits, int stopBits, string hardwareHandshake,
        string softwareHandshake, string parity, bool reportCtsChanges)
    {
        _comSpecSet = false;
        _baudRate = CrestronComSpecHelper.GetBaudRate(baudRate);
        _dataBits = CrestronComSpecHelper.GetDataBits(dataBits);
        _stopBits = CrestronComSpecHelper.GetStopBits(stopBits);
        _parity = CrestronComSpecHelper.GetParity(parity);
        _protocolType = CrestronComSpecHelper.GetProtocol(protocol);
        _reportCtsChanges = reportCtsChanges;
        _hardwareHandshake = CrestronComSpecHelper.GetHwHandshake(hardwareHandshake);
        _softwareHandshake = CrestronComSpecHelper.GetSwHandshake(softwareHandshake);
        _comSpecSet = true;
    }

    /// <inheritdoc />
    public void Enable()
    {
        if (IsEnabled) return;
        if (!_comSpecSet)
        {
            Logger.Warn(
                LogServiceTypes.Common,
                LogDeviceTypes.NotApplicable,
                $"CrestronComPort {Id}",
                "Enable() called before SetComSpec(). Hardware may use invalid settings.");
        }
        
        comPort.SerialDataReceived += ComPortOnSerialDataReceived;

        if (!comPort.Registered)
        {
            if (comPort.Register() != eDeviceRegistrationUnRegistrationResponse.Success)
            {
                Logger.Error(
                    LogServiceTypes.Common,
                    LogDeviceTypes.NotApplicable,
                    $"CrestronComPort {Id}",
                    $"Failed to register comm port:  {comPort.DeviceRegistrationFailureReason}");
                return;
            }
        }

        Logger.Debug(
            LogServiceTypes.Common,
            LogDeviceTypes.NotApplicable,
            $"CrestronComPort {Id}",
            $"Enable() - setting com spec: {_baudRate}, {_dataBits}, {_stopBits}, {_parity}, {_protocolType}");
        
        comPort.SetComPortSpec(
            _baudRate,
            _dataBits,
            _parity,
            _stopBits,
            _protocolType,
            _hardwareHandshake,
            _softwareHandshake,
            _reportCtsChanges);

        _enabled = true;

        var temp = EnableStatusChanged;
        temp?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    public void Disable()
    {
        if (!IsEnabled) return;
        _enabled = false;
        comPort.SerialDataReceived -= ComPortOnSerialDataReceived;
        comPort.UnRegister();

        var temp = EnableStatusChanged;
        temp?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    public void Send(byte[] data)
    {
        if (!CheckEnabled(nameof(Send))) return;
        if (data.Length == 0) return;

        var stringData = Encoding.GetEncoding("ISO-8859-1").GetString(data, 0, data.Length);
        
        Logger.Debug(
            LogServiceTypes.Common,
            LogDeviceTypes.NotApplicable,
            $"CrestronComPort {Id}",
            $"Send(byte[] data) -> {stringData}");
        
        comPort.Send(stringData);
    }

    /// <inheritdoc />
    public void Send(string data)
    {
        if (!CheckEnabled(nameof(Send))) return;
        
        Logger.Debug(
            LogServiceTypes.Common,
            LogDeviceTypes.NotApplicable,
            $"CrestronComPort {Id}",
            $"Send(string data) -> {data}");
        
        comPort.Send(data);
    }

    private void ComPortOnSerialDataReceived(ComPort receivingComPort, ComPortSerialDataEventArgs args)
    {
        var temp = StringDataReceived;
        temp?.Invoke(this, new GenericSingleEventArgs<string>(args.SerialData));

        var byteTemp = ByteDataReceived;
        if (byteTemp == null) return;

        var dataBytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(args.SerialData);
        byteTemp.Invoke(this, new GenericSingleEventArgs<byte[]>(dataBytes));
    }

    private bool CheckEnabled(string methodName)
    {
        if (IsEnabled) return true;

        Logger.Error(
            LogServiceTypes.Common,
            LogDeviceTypes.NotApplicable,
            $"CrestronComPort {Id}",
            $"{methodName}() - Comm port not enabled.");
        return false;
    }
}