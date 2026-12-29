namespace GoblinDomain.Data.DspData;

/// <summary>Aggregate configuration container for all audio subsystem devices and channels.</summary>
public record Audio
{
	/// <summary>Gets or sets the collection of DSP devices in the system.</summary>
	public List<Dsp> Dsps { get; init; } = [];

	/// <summary>Gets or sets the collection of audio channels defined across all DSPs.</summary>
	public List<Channel> Channels { get; init; } = [];
}
