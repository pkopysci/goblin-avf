namespace GoblinHardware.TransportDevices;

/// <summary>
/// Transport commands for the color-coded action buttons found on some remote controls.
/// </summary>
public interface IColorButtonTransports
{
    /// <summary>Press the red color button.</summary>
    void Red();
    /// <summary>Press the green color button.</summary>
    void Green();
    /// <summary>Press the yellow color button.</summary>
    void Yellow();
    /// <summary>Press the blue color button.</summary>
    void Blue();
}
