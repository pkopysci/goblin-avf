namespace GoblinDomain.Data.RoutingData;

/// <summary>Configuration data for an AV routing matrix output destination.</summary>
public record Destination : BaseData
{
	/// <summary>Gets or sets the display label for this destination.</summary>
	public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the icon identifier used to represent this destination on the UI.</summary>
	public string Icon { get; init; } = string.Empty;

	/// <summary>Gets or sets the ID of the matrix switcher this destination is connected to.</summary>
	public string Matrix { get; init; } = string.Empty;

	/// <summary>Gets or sets the physical output number on the matrix for this destination.</summary>
	public int Output { get; init; }

	/// <summary>Gets or sets the routing group this destination belongs to for grouped route operations.</summary>
	public int RoutingGroup { get; init; }

	/// <summary>Gets or sets tags that define special behavior for this destination.</summary>
	public List<string> Tags { get; init; } = [];
}
