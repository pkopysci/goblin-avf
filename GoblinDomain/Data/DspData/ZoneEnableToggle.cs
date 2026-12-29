namespace GoblinDomain.Data.DspData;

/// <summary>A UI toggle control that enables or disables a DSP audio zone.</summary>
public record ZoneEnableToggle
{
	/// <summary>Gets or sets the ID of the audio zone this toggle controls.</summary>
	public string ZoneId { get; init; } = string.Empty;

	/// <summary>Gets or sets the display label for this toggle.</summary>
	public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the DSP signal tag used to enable or disable the zone.</summary>
	public string Tag { get; init; } = string.Empty;
}
