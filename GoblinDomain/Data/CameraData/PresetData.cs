namespace GoblinDomain.Data.CameraData;

/// <summary>A saved pan-tilt-zoom preset position for a camera.</summary>
public record PresetData
{
	/// <summary>Gets or sets the unique identifier for this preset.</summary>
    public string Id { get; init; } = string.Empty;

	/// <summary>Gets or sets the display label for this preset.</summary>
    public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the preset number sent to the camera driver to recall the position.</summary>
    public int Number { get; init; }
}
