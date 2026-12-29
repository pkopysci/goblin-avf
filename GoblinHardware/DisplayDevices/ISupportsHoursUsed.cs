using goblin_tools.GenericEventArgs;

namespace GoblinHardware.DisplayDevices;

/// <summary>
/// Required events and properties for a device that supports usage tracking.
/// </summary>
public interface ISupportsHoursUsed
{
    /// <summary>
    /// Event triggered when a "lamp hours" update is reported by the display driver.
    /// </summary>
    event EventHandler<GenericSingleEventArgs<string>>? HoursUsedChanged;
    
    /// <summary>
    /// Gets the number of hours used as of the last lamp hours response from the driver.
    /// </summary>
    uint HoursUsed { get; }
}