using goblin_tools.GenericEventArgs;

namespace GoblinHardware.DisplayDevices;

/// <summary>
/// Required events, properties, and methods for a device that supports video blank features.
/// </summary>
public interface IVideoBlankDevice
{
    /// <summary>
    /// Event triggered whenever a video blank status is reported by the display.
    /// </summary>
    event EventHandler<GenericSingleEventArgs<string>>? VideoBlankChanged;
 
    /// <summary>
    /// Gets a value indicating whether the video blank is on or off.
    /// true = video is blanked, false = video is active.
    /// </summary>
    bool BlankState { get; }
    
    /// <summary>
    /// Enable video blank on the display hardware (no picture shown).
    /// </summary>
    void VideoBlankOn();

    /// <summary>
    /// Disable video blank on the display hardware (picture is visible).
    /// </summary>
    void VideoBlankOff();
}