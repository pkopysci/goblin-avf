namespace GoblinApplication.Base;

/// <summary>
/// Data transfer object for any device that supports redundancy / backup.
/// </summary>
public class RedundantDeviceInfoContainer : InfoContainer
{
    /// <summary>
    /// Instantiates a new instance of <see cref="RedundantDeviceInfoContainer"/>
    /// </summary>
    public RedundantDeviceInfoContainer(
        string id,
        string label,
        string icon,
        List<string> tags,
        bool isOnline
        ) : base(id, label, icon, tags, isOnline)
    {
    }
    
    /// <summary>
    /// True = the backup device is active (possible issue with the primary device)
    /// </summary>
    public bool RedundantDeviceActive { get; init; }
    
    /// <summary>
    /// True = backup device is online, false = unable to establish a connection with the backup device.
    /// </summary>
    public bool RedundantDeviceOnline { get; init; }
    
    /// <summary>
    /// True = the backup device has been configured and should be monitored.
    /// </summary>
    public bool RedundantDeviceExists { get; init; }
}