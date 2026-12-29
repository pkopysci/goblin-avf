using goblin_tools.SerialComs;

namespace GoblinHardware.EndpointDevices;

/// <summary>
/// Required interface features for any endpoint device that supports serial IO (rs-232).
/// </summary>
public interface ISerialEndpoint
{
    /// <summary>
    /// Get the target com port in the collection of available ports on the device.
    /// </summary>
    /// <param name="port">the index of the port to reference. Cannot be less than or greater than the total number
    /// of comm ports supported by the device.</param>
    /// <returns>the target com ports</returns>
    /// <exception cref="ArgumentOutOfRangeException"> if 'port' is out of the com port collection bounds.</exception>
    ISerialPort? GetComPort(int port);
}