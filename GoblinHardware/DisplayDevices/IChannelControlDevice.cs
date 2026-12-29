namespace GoblinHardware.DisplayDevices;

/// <summary>
/// Required members for any video device that supports on-device TV channel control.
/// </summary>
public interface IChannelControlDevice
{
    /// <summary>
    /// Increase the channel number by 1.
    /// </summary>
    public void ChannelUp();
    
    /// <summary>
    /// Decrease the channel number by 1.
    /// </summary>
    public void ChannelDown();
}