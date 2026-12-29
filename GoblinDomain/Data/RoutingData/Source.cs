namespace GoblinDomain.Data.RoutingData;

/// <summary>Configuration data for an AV routing matrix input source.</summary>
public record Source : BaseData
{
	/// <summary>A sentinel source representing no selection; returned when a source cannot be found.</summary>
	public static readonly Source Empty = new()
	{
		Id = "SRCEMPTY",
		Label = "EMPTY SOURCE",
		Icon = "alert",
		Input = 0,
		Control = string.Empty,
		Matrix = string.Empty,
		Tags = []
	};

	/// <summary>Gets or sets the display label for this source.</summary>
	public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the icon identifier used to represent this source on the UI.</summary>
	public string Icon { get; init; } = string.Empty;

	/// <summary>Gets or sets the control or activity identifier activated when this source is selected.</summary>
	public string Control { get; init; } = string.Empty;

	/// <summary>Gets or sets the ID of the matrix switcher this source is connected to.</summary>
	public string Matrix { get; init; } = string.Empty;

	/// <summary>Gets or sets the physical input number on the matrix for this source.</summary>
	public int Input { get; init; }

	/// <summary>Gets or sets tags that define special behavior for this source.</summary>
	public List<string> Tags { get; init; } = [];
}
