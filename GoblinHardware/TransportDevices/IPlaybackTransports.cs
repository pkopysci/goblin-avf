namespace GoblinHardware.TransportDevices;

/// <summary>
/// Transport commands for media playback control (Blu-ray, DVD, streaming, etc.).
/// </summary>
public interface IPlaybackTransports
{
    /// <summary>Gets a value indicating whether this device supports an eject function.</summary>
    bool SupportsEject { get; }
    /// <summary>Gets a value indicating whether this device supports recording.</summary>
    bool SupportsRecord { get; }
    /// <summary>Begin or resume media playback.</summary>
    void Play();
    /// <summary>Pause media playback.</summary>
    void Pause();
    /// <summary>Stop media playback and return to the beginning.</summary>
    void Stop();
    /// <summary>Begin recording if supported.</summary>
    void Record();
    /// <summary>Fast-forward through the media.</summary>
    void ScanForward();
    /// <summary>Rewind through the media.</summary>
    void ScanReverse();
    /// <summary>Skip to the next chapter or track.</summary>
    void SkipForward();
    /// <summary>Skip to the previous chapter or track.</summary>
    void SkipReverse();
    /// <summary>Eject the media disc if the device supports it.</summary>
    void Eject();
}
