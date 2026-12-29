namespace GoblinDomain.Data.LightingData;

/// <summary>Configuration data for a single lighting zone or scene within a lighting controller.</summary>
public record LightingAttribute : BaseData
{
	/// <summary>Gets or sets the display label for this zone or scene.</summary>
	public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the index of this zone or scene on the lighting controller.</summary>
	public int Index { get; init; }

	/// <summary>Gets or sets tags that define special behavior for this zone or scene.</summary>
	public List<string> Tags { get; init; } = [];
}
