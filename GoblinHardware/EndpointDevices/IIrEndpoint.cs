using goblin_tools.IrComs;

namespace GoblinHardware.EndpointDevices;

/// <summary>
/// Required interface features for any endpoint device that supports IR output.
/// </summary>
public interface IIrEndpoint
{
    /// <summary>
    /// Get the target IR port in the collection of available ports on the device.
    /// </summary>
    /// <param name="port">the index of the port to reference.</param>
    /// <returns>The target com IR port if it exists.</returns>
    /// <exception cref="ArgumentOutOfRangeException"> if 'port' is out of the com port collection bounds.</exception>
    IIrPort GetIrPort(int port);
}