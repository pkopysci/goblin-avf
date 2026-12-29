using System.Collections.ObjectModel;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data;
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

namespace GoblinDomain;

/// <summary>
/// Implementation of the Domain hardware provider service.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="DomainService"/> class.
/// </remarks>
/// <param name="configuration">The configuration object representing the system setup.</param>
public sealed class DomainService(DataContainer configuration) : IDomainService
{
	private readonly DataContainer config = configuration;

	/// <summary>
	/// Initializes a new instance of the <see cref="DomainService"/> class.
	/// </summary>
	public DomainService()
		: this(new DataContainer())
	{
	}

	/// <inheritdoc/>
	public ReadOnlyCollection<Display> Displays => (config.Displays ?? []).AsReadOnly();

	/// <inheritdoc/>
	public ReadOnlyCollection<Dsp> Dsps => (config.Audio?.Dsps ?? []).AsReadOnly();

	/// <inheritdoc/>
	public ReadOnlyCollection<Channel> AudioChannels => (config.Audio?.Channels ?? []).AsReadOnly();

	/// <inheritdoc/>
	public ReadOnlyCollection<Camera> Cameras => (config.Cameras ?? []).AsReadOnly();

	/// <inheritdoc/>
	public ReadOnlyCollection<LightingInfo> Lighting => (config.LightingControllers ?? []).AsReadOnly();

	/// <inheritdoc/>
	public ReadOnlyCollection<UserInterface> UserInterfaces => (config.UserInterfaces ?? []).AsReadOnly();

	/// <inheritdoc/>
	public ReadOnlyCollection<Endpoint> Endpoints => (config.Endpoints ?? []).AsReadOnly();

	/// <inheritdoc/>
	public ReadOnlyCollection<Bluray> Blurays => (config.Blurays ?? []).AsReadOnly();

	/// <inheritdoc/>
	public ReadOnlyCollection<CableBox> CableBoxes => (config.CableBoxes ?? []).AsReadOnly();

	/// <inheritdoc/>
	public ReadOnlyCollection<VideoWall> VideoWalls => (config.VideoWalls ?? []).AsReadOnly();

	/// <inheritdoc/>
	public FusionInfo Fusion => config.FusionInfo ?? new FusionInfo();

	/// <inheritdoc/>
	public Routing RoutingInfo => config.Routing ?? new Routing();

	/// <inheritdoc/>
	public RoomInfo RoomInfo => config.RoomInfo ?? new RoomInfo();

	/// <inheritdoc/>
	public ServerInfo ServerInfo => config.ServerInfo ?? new ServerInfo();

	/// <inheritdoc/>
	public Display GetDisplay(string id)
	{
		ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));
		var found = config.Displays.FirstOrDefault(x => x.Id == id);
		if (found == null)
		{
			Logger.Warn(
				LogServiceTypes.Domain,
				LogDeviceTypes.NotApplicable,
				nameof(GetDisplay),
				$"Display with id {id} not found");
		}

		return found ?? new Display();
	}

	/// <inheritdoc/>
	public Dsp GetDsp(string id)
	{
		ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));

		var found = config.Audio.Dsps.FirstOrDefault(x => x.Id == id);
		if (found == null)
		{
			Logger.Warn(
				LogServiceTypes.Domain,
				LogDeviceTypes.NotApplicable,
				nameof(GetDsp),
				$"Dsp with id {id} not found");
		}

		return found ?? new Dsp();
	}

	/// <inheritdoc/>
	public Camera GetCamera(string id)
	{
		ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));

		var found = config.Cameras.FirstOrDefault(x => x.Id == id);
		if (found == null)
		{
			Logger.Warn(
				LogServiceTypes.Domain,
				LogDeviceTypes.NotApplicable,
				nameof(GetCamera),
				$"Camera with id {id} not found");
		}

		return found ?? new Camera();
	}

	/// <inheritdoc/>
	public LightingInfo GetLightingInfo(string id)
	{
		ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));

		var found = config.LightingControllers.FirstOrDefault(x => x.Id == id);
		if (found == null)
		{
			Logger.Warn(
				LogServiceTypes.Domain,
				LogDeviceTypes.NotApplicable,
				nameof(GetLightingInfo),
				$"Lighting with id {id} not found");
		}

		return found ?? new LightingInfo();
	}

	/// <inheritdoc/>
	public UserInterface GetUserInterface(string id)
	{
		ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));

		var found = config.UserInterfaces.FirstOrDefault(x => x.Id == id);
		if (found == null)
		{
			Logger.Warn(
				LogServiceTypes.Domain,
				LogDeviceTypes.NotApplicable,
				nameof(GetUserInterface),
				$"User interface {id} not found");
		}

		return found ?? new UserInterface();
	}

	/// <inheritdoc/>
	public Endpoint GetEndpoint(string id)
	{
		ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));

		var found = config.Endpoints.FirstOrDefault(x => x.Id == id);
		if (found == null)
		{
			Logger.Warn(
				LogServiceTypes.Domain,
				LogDeviceTypes.NotApplicable,
				nameof(GetEndpoint),
				$"Endpoint with id {id} not found");
		}

		return found ?? new Endpoint();
	}

	/// <inheritdoc/>
	public Bluray GetBluray(string id)
	{
		ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));

		var found = config.Blurays.FirstOrDefault(x => x.Id == id);
		if (found == null)
		{
			Logger.Warn(
				LogServiceTypes.Domain,
				LogDeviceTypes.NotApplicable,
				nameof(GetBluray),
				$"Blu-ray with id {id} not found");
		}

		return found ?? new Bluray();
	}

	/// <inheritdoc/>
	public CableBox GetCableBox(string id)
	{
		ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));

		var found = config.CableBoxes.FirstOrDefault(x => x.Id == id);
		if (found == null)
		{
			Logger.Warn(
				LogServiceTypes.Domain,
				LogDeviceTypes.NotApplicable,
				nameof(GetCableBox),
				$"CableBox with id {id} not found");
		}

		return found ?? new CableBox();
	}

	/// <inheritdoc/>
	public VideoWall GetVideoWall(string id)
	{
		ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));

		var found = config.VideoWalls.FirstOrDefault(x => x.Id == id);
		if (found == null)
		{
			Logger.Warn(
				LogServiceTypes.Domain,
				LogDeviceTypes.NotApplicable,
				nameof(GetVideoWall),
				$"VideoWall with id {id} not found.");
		}

		return found ?? new VideoWall();
	}
}
