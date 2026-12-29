using goblin_tools.GenericEventArgs;

namespace goblin_tools.SerialComs;

/// <summary>
/// Minimum events, properties, and methods for any communication implementation that uses serial control.
/// </summary>
public interface ISerialPort
{
    /// <summary>
    /// Event triggered whenever any data is received from the serial comm port.
    /// Arg = the string representation of the data received.
    /// </summary>
    event EventHandler<GenericSingleEventArgs<string>>? StringDataReceived;

    /// <summary>
    /// Event triggered whenever any data is received from the serial comm port.
    /// Arg = the byte array representation of the data received.
    /// </summary>
    event EventHandler<GenericSingleEventArgs<byte[]>>? ByteDataReceived;

    /// <summary>
    /// Event triggered whenever the comm port enable status changed, typically triggered by a call to Enable() or Disable().
    /// </summary>
    event EventHandler? EnableStatusChanged;

    /// <summary>
    /// True = the comm port is enabled for sending and receiving data, false = disabled.
    /// </summary>
    bool IsEnabled { get; }

    /// <summary>
    /// A unique ID used to reference this object.
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Set the configuration specifications for the com port.
    /// </summary>
    void SetComSpec(
        string protocol,
        int baudRate,
        int dataBits,
        int stopBits,
        string hardwareHandshake,
        string softwareHandshake,
        string parity,
        bool reportCtsChanges
    );

    /// <summary>
    /// Register the comm port and begin monitoring for device response.
    /// </summary>
    void Enable();

    /// <summary>
    /// Unregister the comm port and stop monitoring for device response.
    /// </summary>
    void Disable();

    /// <summary>
    /// Send a command to the device as a byte array. This will do nothing if the comm port has not been enabled.
    /// </summary>
    /// <param name="data">The byte data to send.</param>
    void Send(byte[] data);

    /// <summary>
    /// Send a command to the device as a string. This will do nothing if the comm port has not been enabled
    /// </summary>
    /// <param name="data">The string data to send.</param>
    void Send(string data);
}