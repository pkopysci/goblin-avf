using GoblinDomain.Data.ConnectionData;

namespace GoblinDomain.Data.CameraData;

/// <summary>Configuration data for a PTZ or fixed camera device.</summary>
public record Camera : BaseData
{
	/// <summary>Gets or sets the display label for the camera.</summary>
	public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the driver class name used to control the camera.</summary>
	public string ClassName { get; init; } = string.Empty;

	/// <summary>Gets or sets the connection settings used to control the camera.</summary>
	public Connection Connection { get; init; } = new();

	/// <summary>Gets or sets the collection of preset positions defined for the camera.</summary>
	public List<PresetData> Presets { get; init; } = [];

	/// <summary>Gets or sets tags that define special behavior for the camera.</summary>
	public List<string> Tags { get; init; } = [];
}
