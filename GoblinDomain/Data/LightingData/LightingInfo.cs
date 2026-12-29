using GoblinDomain.Data.ConnectionData;

namespace GoblinDomain.Data.LightingData;

/// <summary>Configuration data for a lighting control system or controller device.</summary>
public record LightingInfo : BaseData
{
	/// <summary>Gets or sets the display label for this lighting controller.</summary>
	public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the driver class name used to control this lighting system.</summary>
	public string ClassName { get; init; } = string.Empty;

	/// <summary>Gets or sets the ID of the scene to activate when the system powers on.</summary>
	public string StartupSceneId { get; init; } = string.Empty;

	/// <summary>Gets or sets the ID of the scene to activate when the system shuts down.</summary>
	public string ShutdownSceneId { get; init; } = string.Empty;

	/// <summary>Gets or sets tags that define special behavior for this lighting controller.</summary>
	public List<string> Tags { get; init; } = [];

	/// <summary>Gets or sets the connection settings used to control this lighting controller.</summary>
	public Connection Connection { get; init; } = new();

	/// <summary>Gets or sets the lighting zones controllable by this system.</summary>
	public List<LightingAttribute> Zones { get; init; } = [];

	/// <summary>Gets or sets the lighting scenes available on this controller.</summary>
	public List<LightingAttribute> Scenes { get; init; } = [];
}
