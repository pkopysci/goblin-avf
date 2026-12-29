using GoblinApplication.Base;

namespace GoblinApplication.AudioControl;

/// <summary>
/// Data transfer object for audio DSP devices.
/// </summary>
public class DspInfoContainer : InfoContainer
{
    /// <summary>
    /// Creates a new instance of <see cref="DspInfoContainer"/>
    /// </summary>
    public DspInfoContainer(string id, string label, string icon, List<string> tags, bool isOnline = false)
        : base(id, label, icon, tags, isOnline)
    {
    }

    /// <summary>
    /// A collection of all triggerable presets associated with the device.
    /// </summary>
    public List<InfoContainer> Presets { get; init; } = [];
}