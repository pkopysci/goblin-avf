namespace goblin_tools.Logging.LoggingTypes;

/// <summary>
/// supported device identifiers for the {device} portion of a log message.
/// </summary>
public enum LogDeviceTypes
{
    /// <summary>
    /// Use if the device plugin is not a standard type.
    /// </summary>
    NotApplicable = 0,
    /// <summary>
    /// Logging device is a display.
    /// </summary>
    Display,
    /// <summary>
    /// Logging device is an AV router.
    /// </summary>
    Avr,
    /// <summary>
    /// Logging device is an audio DSP.
    /// </summary>
    Dsp,
    /// <summary>
    /// Logging device is a cable TV tuner.
    /// </summary>
    Ctv,
    /// <summary>
    /// Logging device is a Blu-ray player.
    /// </summary>
    Bluray,
    /// <summary>
    /// Logging device is a video wall controller.
    /// </summary>
    VideoWall,
    /// <summary>
    /// Logging device is a lighting controller.
    /// </summary>
    Lighting,
    /// <summary>
    /// Logging device is a PTZ or other camera type.
    /// </summary>
    Camera,
    /// <summary>
    /// Logging device is a IR, RS-232, TCP/IP, or other I/O extension.
    /// </summary>
    Endpoint,
    /// <summary>
    /// Logging device is a user interface.
    /// </summary>
    UserInterface,
}