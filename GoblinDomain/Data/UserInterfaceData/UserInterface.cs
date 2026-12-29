namespace GoblinDomain.Data.UserInterfaceData;

/// <summary>
/// Configuration data for a single user interface.
/// </summary>
public record UserInterface : BaseData
{
	/// <summary>
	/// Gets or sets the IP-ID used to connect to the user interface. This is an integer representation
	/// of a hex value.
	/// </summary>
	public int IpId { get; init; }

	/// <summary>
	/// The smart graphics data library needed if the UI is a VTPro-e based project.
	/// </summary>
	public string Sgd { get; init; } = string.Empty;

	/// <summary>
	/// Gets or sets the default activity to present when the system enters the active state.
	/// </summary>
	public string DefaultActivity { get; init; } = string.Empty;

	/// <summary>
	/// Gets or sets the collection of main menu items to display on the UI.
	/// </summary>
	public List<MenuItem> Menu { get; init; } = [];

	/// <summary>
	/// Collection of tags that can define special behavior for the UI.
	/// </summary>
	public List<string> Tags { get; init; } = [];

	/// <summary>Gets or sets the driver class name for custom UI panel types.</summary>
	public string ClassName { get; init; } = string.Empty;

	/// <summary>Gets or sets the driver library file containing the UI panel class.</summary>
	public string Library { get; init; } = string.Empty;
}
