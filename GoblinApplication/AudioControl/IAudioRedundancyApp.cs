using GoblinApplication.Base;
using goblin_tools.GenericEventArgs;

namespace GoblinApplication.AudioControl;

/// <summary>
/// required events and other properties/methods for supporting an audio device that includes backup device features.
/// </summary>
public interface IAudioRedundancyApp
{
    /// <summary>
    /// Triggered when an audio device changes from the primary to back-up device, or back-up to primary.
    /// Arg = the ID of the audio device that changed.
    /// </summary>
    event EventHandler<GenericSingleEventArgs<string>>? AudioDeviceRedundancyChanged;
    
    /// <summary>
    /// Triggered when an audio device that includes a backup/redundant device detects a connection change in backup
    /// device.
    /// Arg = the ID of the audio device that changed.
    /// </summary>
    event EventHandler<GenericSingleEventArgs<string>>? AudioDeviceBackupConnectionChanged;

    /// <summary>
    /// Attempt to get information on an audio device that supports redundancy.
    /// </summary>
    /// <param name="id">The unique ID of the dsp or other audio device.</param>
    /// <returns>an data object containing redundancy state information. Returns NULL if no match to id was found.</returns>
    RedundantDeviceInfoContainer? GetRedundantAudioDevice(string id);

    /// <summary>
    /// Get all audio devices that support redundant backup.
    /// </summary>
    /// <returns>A collection of data objects that represent all audio devices that support redundancy.</returns>
    IReadOnlyCollection<RedundantDeviceInfoContainer> GetAllRedundantAudioDevices();
}