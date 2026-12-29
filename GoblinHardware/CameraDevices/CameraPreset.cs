namespace GoblinHardware.CameraDevices;

/**
 * Data type for a single preset element.
 */
public readonly struct CameraPreset
{
    /// <summary>
    /// A unique id used to reference this preset.
    /// </summary>
    public string Id { get; init; }
    
    /// <summary>
    /// camera-defined integer value
    /// </summary>
    public int Number { get; init; }
}