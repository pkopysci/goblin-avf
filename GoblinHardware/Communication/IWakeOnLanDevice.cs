namespace GoblinHardware.Communication;

/// <summary>
/// Required properties and methods for any devices that requires Wake-On-LAN for power on.
/// </summary>
public interface IWakeOnLanDevice
{
    /// <summary>
    /// Set data that will be used when sending the magic packet to the device. this must be called before Initialize().
    /// </summary>
    /// <param name="macAddress">The mac address of the devices in byte array form.</param>
    /// <param name="broadcastAddress">The target broadcast address. Default is 255.255.255.255.</param>
    /// <param name="broadcastPort">The port that the device is listening on. Defaults to 9.</param>
    void SetWakeOnLanData(byte[] macAddress, string broadcastAddress = "255.255.255.255", uint broadcastPort = 9);
}