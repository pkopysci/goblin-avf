namespace GoblinDomain.Data.DspData;

/// <summary>A DSP program preset that can be recalled to restore a saved audio configuration.</summary>
public record Preset : BaseData
{
	/// <summary>Gets or sets the preset bank name on the DSP.</summary>
	public string Bank { get; init; } = string.Empty;

	/// <summary>Gets or sets the preset index within the bank.</summary>
	public int Index { get; init; }

	/// <summary>Gets or sets tags that define special behavior for this preset.</summary>
	public List<string> Tags { get; init; } = [];
}
