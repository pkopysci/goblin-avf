namespace GoblinDomain.Data.RoomInfoData;

/// <summary>
/// Configuration item for setting the basic room information in the system.
/// </summary>
public record RoomInfo : BaseData
{
	/// <summary>
	/// Gets or sets the name / number of the room from the config.
	/// </summary>
	public string RoomName { get; init; } = string.Empty;

	/// <summary>
	/// Gets or sets the phone number or other contact information in the config.
	/// </summary>
	public string HelpContact { get; init; } = string.Empty;

	/// <summary>
	/// What system behavior will be expected by this system (baseline, active, lecture).
	/// </summary>
	public string SystemType { get; init; } = string.Empty;

	/// <summary>Gets or sets the hour (0–23) at which the system will automatically shut down.</summary>
	public int ShutdownHour { get; init; }

	/// <summary>Gets or sets the minute (0–59) at which the system will automatically shut down.</summary>
	public int ShutdownMinute { get; init; }

	/// <summary>
	/// The application service plug-in used to drive the room. If this is empty then the default
	/// choice related to "SystemType" will be loaded.
	/// </summary>
	public Logic Logic { get; init; } = new();

	/// <summary>
	/// A collection of context-specific tags that can be used to identify the application service or
	/// inform custom plugin behavior.
	/// </summary>
	public List<string> Tags = [];
}
