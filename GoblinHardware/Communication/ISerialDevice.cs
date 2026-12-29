using goblin_tools.SerialComs;

namespace GoblinHardware.Communication;

/// <summary>
/// Required features for any device that uses serial communications for control.
/// </summary>
public interface ISerialDevice
{
    /// <summary>
    /// Sets the internal com port used to send and receive data.
    /// </summary>
    /// <param name="port">The standard serial port control implementation.</param>
    void SetSerialControlPort(ISerialPort port);
}