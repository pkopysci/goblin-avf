using GoblinDomain.Data.CameraData;
using GoblinDomain.Data.DisplayData;
using GoblinDomain.Data.DspData;
using GoblinDomain.Data.EndpointData;
using GoblinDomain.Data.FusionData;
using GoblinDomain.Data.LightingData;
using GoblinDomain.Data.RoomInfoData;
using GoblinDomain.Data.RoutingData;
using GoblinDomain.Data.TransportDeviceData;
using GoblinDomain.Data.UserInterfaceData;
using GoblinDomain.Data.VideoWallData;

namespace GoblinDomain.Data;

/// <summary>
/// Object representation of the JSON configuration file.
/// </summary>
public record DataContainer
{
	/// <summary>Gets or sets the remote dependency server connection settings.</summary>
	public ServerInfo ServerInfo { get; init; } = new();

	/// <summary>Gets or sets basic room identification and metadata.</summary>
	public RoomInfo RoomInfo { get; init; } = new();

	/// <summary>Gets or sets all user interface panel definitions.</summary>
	public List<UserInterface> UserInterfaces { get; init; } = [];

	/// <summary>Gets or sets all display device definitions.</summary>
	public List<Display> Displays { get; init; } = [];

	/// <summary>Gets or sets the audio/video routing matrix configuration.</summary>
	public Routing Routing { get; init; } = new();

	/// <summary>Gets or sets the audio subsystem configuration, including DSPs and channels.</summary>
	public Audio Audio { get; init; } = new();

	/// <summary>Gets or sets all camera device definitions.</summary>
	public List<Camera> Cameras { get; init; } = [];

	/// <summary>Gets or sets all Blu-ray player definitions.</summary>
	public List<Bluray> Blurays { get; init; } = [];

	/// <summary>Gets or sets all cable box device definitions.</summary>
	public List<CableBox> CableBoxes { get; init; } = [];

	/// <summary>Gets or sets all lighting controller definitions.</summary>
	public List<LightingInfo> LightingControllers { get; init; } = [];

	/// <summary>Gets or sets all audio/video endpoint definitions.</summary>
	public List<Endpoint> Endpoints { get; init; } = [];

	/// <summary>Gets or sets all video wall controller definitions.</summary>
	public List<VideoWall> VideoWalls { get; init; } = [];

	/// <summary>Gets or sets the Fusion integration configuration.</summary>
	public FusionInfo FusionInfo { get; init; } = new();
}
