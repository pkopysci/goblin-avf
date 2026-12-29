namespace GoblinHardware.Communication;

/// <summary>
/// Properties and methods common to all devices that are TCP-IP controlled.
/// </summary>
public interface ITcpDevice
{
    /// <summary>
    /// Set the TCP connection information before calling BaseDevice.Initialize() and BaseDevice.Connect().
    /// </summary>
    /// <param name="host">The Ip address or hostname of the device.</param>
    /// <param name="port">The TCP port used to connect to the device.</param>
    void SetTcpConnectionInfo(string host, int port);
}