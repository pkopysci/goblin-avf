namespace GoblinHardware.TransportDevices;

/// <summary>
/// Transport commands specific to digital cable set-top box navigation.
/// </summary>
public interface IDigitalCableTransports
{
    /// <summary>Open the main on-screen menu.</summary>
    void Menu();
    /// <summary>Scroll up one page in a list or guide.</summary>
    void PageUp();
    /// <summary>Scroll down one page in a list or guide.</summary>
    void PageDown();
}
