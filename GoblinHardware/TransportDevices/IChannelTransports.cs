namespace GoblinHardware.TransportDevices;

/// <summary>
/// Transport commands for channel navigation and numeric digit entry.
/// </summary>
public interface IChannelTransports
{
    /// <summary>Enter a single numeric digit for channel selection.</summary>
    /// <param name="digit">The digit value (0–9) to enter.</param>
    void Digit(ushort digit);
    /// <summary>Enter a dash separator during channel number entry (e.g., 5-1).</summary>
    void Dash();
    /// <summary>Increment to the next channel.</summary>
    void ChannelUp();
    /// <summary>Decrement to the previous channel.</summary>
    void ChannelDown();
}
