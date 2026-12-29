namespace GoblinDomain.Data.DspData;

/// <summary>Configuration data for a single DSP audio channel.</summary>
public record Channel : BaseData
{
	/// <summary>Gets or sets the DSP signal tag used to control the channel level.</summary>
	public string LevelControlTag { get; init; } = string.Empty;

	/// <summary>Gets or sets the DSP signal tag used to mute or unmute the channel.</summary>
	public string MuteControlTag { get; init; } = string.Empty;

	/// <summary>Gets or sets the DSP signal tag used to select the channel's audio router input.</summary>
	public string RouterControlTag { get; init; } = string.Empty;

	/// <summary>Gets or sets the ID of the DSP this channel belongs to.</summary>
	public string DspId { get; init; } = string.Empty;

	/// <summary>Gets or sets the input index on the DSP's internal audio router.</summary>
	public int RouterIndex { get; init; }

	/// <summary>Gets or sets the DSP bank index for this channel.</summary>
	public int BankIndex { get; init; }

	/// <summary>Gets or sets the display label for this channel.</summary>
	public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the icon identifier used to represent this channel on the UI.</summary>
	public string Icon { get; init; } = string.Empty;

	/// <summary>Gets or sets the maximum fader level (dB or percent) for this channel.</summary>
	public int LevelMax { get; init; }

	/// <summary>Gets or sets the minimum fader level (dB or percent) for this channel.</summary>
	public int LevelMin { get; init; }

	/// <summary>Gets or sets the zone enable toggles associated with this channel.</summary>
	public List<ZoneEnableToggle> ZoneEnableToggles { get; init; } = [];

	/// <summary>Gets or sets tags that define special behavior for this channel.</summary>
	public List<string> Tags { get; init; } = [];
}
