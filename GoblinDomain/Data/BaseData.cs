namespace GoblinDomain.Data;

/// <summary>
/// Base data object for all configuration items.
/// </summary>
public record BaseData
{
	/// <summary>
	/// Gets or sets a Unique identifier for the data object.
	/// Used to reference the information during runtime.
	/// </summary>
	public string Id { get; init; } = string.Empty;
	
	/// <summary>
	/// Gets or sets the hardware manufacturer, if relevant. Defaults to the empty string.
	/// </summary>
	public string Manufacturer { get; init; } = string.Empty;
	
	/// <summary>
	/// Gets or sets the device name as defined by the manufacturer. Defaults to the empty string.
	/// </summary>
	public string Model { get; init; } = string.Empty;
}
