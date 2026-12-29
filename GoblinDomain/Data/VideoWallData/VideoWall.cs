using GoblinDomain.Data.ConnectionData;

namespace GoblinDomain.Data.VideoWallData;

/// <summary>Configuration data for a video wall controller device.</summary>
public record VideoWall : BaseData
{
	/// <summary>Gets or sets the display label for this video wall.</summary>
    public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the driver class name used to control this video wall.</summary>
    public string ClassName { get; init; } = string.Empty;

	/// <summary>Gets or sets tags that define special behavior for this video wall.</summary>
    public List<string> Tags { get; init; } = [];

	/// <summary>Gets or sets the connection settings used to control this video wall.</summary>
    public Connection Connection { get; init; } = new();
}
