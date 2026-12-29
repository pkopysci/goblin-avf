using goblin_tools.GenericEventArgs;

namespace GoblinHardware.AudioDevices;

/// <summary>
/// Required members for any DSP or other audio device that supports external control of internal logic trigger event.
/// </summary>
public interface IDspLogicTriggerSupport
{
    /// <summary>
    /// Triggered whenever a monitored trigger control changes. arg value is the id of the trigger that changed.
    /// </summary>
    event EventHandler<GenericSingleEventArgs<string>>? DspLogicTriggerStateChanged; 
    
    /// <summary>
    /// add a logic trigger control to the internal collection.
    /// </summary>
    /// <param name="id">The unique ID of the control. This is used for internal referencing.</param>
    /// <param name="tagName">The named control or tag name used in the DSP design.</param>
    /// <param name="tags">A collection of any custom or informational tags associated with the control.</param>
    void AddDspLogicTrigger(string id, string tagName, List<string> tags);
    
    /// <summary>
    /// activate a logic trigger control on the DSP device.
    /// </summary>
    /// <param name="id">the unique ID of the trigger to activate.</param>
    void PulseDspLogicTrigger(string id);
}