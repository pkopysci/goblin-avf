using GoblinDomain.Data.ConnectionData;
using GoblinDomain.Data.DriverData;

namespace GoblinDomain.Data.DisplayData;

/// <summary>Configuration data for a display device such as a projector or flat panel.</summary>
public record Display : BaseData
{
	/// <summary>Gets or sets the display label shown on the UI for this display.</summary>
	public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the icon identifier used to represent this display on the UI.</summary>
	public string Icon { get; init; } = string.Empty;

	/// <summary>Gets or sets tags that define special behavior for this display.</summary>
	public List<string> Tags { get; init; } = [];

	/// <summary>Gets or sets a value indicating whether this display has a motorized projection screen.</summary>
	public bool HasScreen { get; init; }

	/// <summary>Gets or sets the ID of the relay controller used to raise and lower the projection screen.</summary>
	public string RelayController { get; init; } = string.Empty;

	/// <summary>Gets or sets the relay number used to raise the projection screen.</summary>
	public int ScreenUpRelay { get; init; }

	/// <summary>Gets or sets the relay number used to lower the projection screen.</summary>
	public int ScreenDownRelay { get; init; }

	/// <summary>Gets or sets the matrix input index assigned to the lectern position for this display.</summary>
	public int LecternInput { get; init; }

	/// <summary>Gets or sets the matrix input index assigned to the station position for this display.</summary>
	public int StationInput { get; init; }

	/// <summary>Gets or sets the connection settings used to control this display.</summary>
	public Connection Connection { get; init; } = new();

	/// <summary>Gets or sets driver-specific configuration attributes for this display.</summary>
	public List<UserAttribute> UserAttributes { get; init; } = [];

	/// <summary>Gets or sets custom IR or serial commands for non-standard display functions.</summary>
	public CustomCommands CustomCommands { get; init; } = new();
}
