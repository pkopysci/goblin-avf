using System.Collections.ObjectModel;
using Crestron.SimplSharpPro;
using GoblinApplication.AudioControl;
using GoblinApplication.AvRouting;
using GoblinApplication.Base;
using GoblinApplication.DisplayControl;
using GoblinApplication.EndpointControl;
using GoblinApplication.LightingControl;
using GoblinApplication.SystemPower;
using GoblinApplication.TransportControl;
using GoblinApplication.UserInterface;
using goblin_tools.GenericEventArgs;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain;
using GoblinHardware;
using GoblinHardware.DisplayDevices;
using GoblinHardware.EndpointDevices;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

namespace GoblinApplication;
/// <summary>
/// Class for controlling interactions between the external control interfaces and the hardware service.
/// A plugin can use this class to override functionality for a custom application service without needing to completely
/// rewrite the IApplicationService implementation.
/// </summary>
public class ApplicationService :
	IApplicationService,
	IAvIpMatrixApp,
	IAudioRedundancyApp,
	IAudioPresetApp,
	IDisposable
{
	/// <summary>
	/// Collection of objects that need to be disposed when this object is disposed.
	/// </summary>
	protected readonly List<IDisposable> Disposables = [];
	
	/// <summary>
	/// Collection of all user interfaces defined in the configuration.
	/// </summary>
	protected List<UserInterfaceDataContainer> InterfaceData;
	
	/// <summary>
	/// internal control object for managing display control state.
	/// </summary>
	protected IDisplayControlApp DisplayControl;
	
	/// <summary>
	/// Internal control object for managing system power state and requests
	/// </summary>
	protected ISystemPowerApp SystemPowerControl;
	
	/// <summary>
	/// Internal control object for managing relay endpoint control requests.
	/// </summary>
	protected IEndpointControlApp EndpointControl;
	
	/// <summary>
	/// The hardware device interface manager part of the AV framework.
	/// </summary>
	protected IInfrastructureService HwService;
	
	/// <summary>
	/// The system configuration representation of the AV Framework.
	/// </summary>
	protected IDomainService Domain;
	
	/// <summary>
	/// Internal control object for managing audio state and requests.
	/// </summary>
	protected IAudioControlApp AudioControl;
	
	/// <summary>
	/// Internal control object for managing video routing state and requests.
	/// </summary>
	protected IAvRoutingApp RoutingControl;
	
	/// <summary>
	/// Internal control object for managing dvd, cable TV, and other transport-based requests.
	/// </summary>
	protected ITransportControlApp TransportControl;
	
	/// <summary>
	/// Internal control object for managing all lighting states and requests.
	/// </summary>
	protected ILightingControlApp LightingControl;
	
	/// <summary>
	/// Flag to indicate whether to use an AV Router in the configuration for video mute and freeze or if these controls
	/// should be sent to the individual displays.
	/// </summary>
	protected bool UseAvrMuteFreeze;

	/// <summary>
	/// The base entry point that orchestrates the application service.
	/// </summary>
	protected CrestronControlSystem ParentControl;

	private bool _disposed;

	/// <summary>
	/// Allows an object to try to free resources and perform other cleanup operations before it is reclaimed by garbage collection.
	/// </summary>
	~ApplicationService()
	{
		Dispose(false);
	}

	/// <inheritdoc/>
	public virtual void Initialize(IInfrastructureService hwService, IDomainService domain, CrestronControlSystem parent)
	{
		Domain = domain;
		HwService = hwService;
		ParentControl = parent;

		SystemPowerControl = ApplicationControlFactory.CreateSystemPower();
		if (SystemPowerControl is IDisposable disposablePower)
		{
			Disposables.Add(disposablePower);
		}

		DisplayControl = ApplicationControlFactory.CreateDisplayControl(hwService, domain, this);
		if (DisplayControl is IDisposable disposableDisplay)
		{
			Disposables.Add(disposableDisplay);
		}

		EndpointControl = ApplicationControlFactory.CreateEndpointControl(hwService, domain);
		if (EndpointControl is IDisposable disposableEndpoint)
		{
			Disposables.Add(disposableEndpoint);
		}

		AudioControl = ApplicationControlFactory.CreateAudioControl(hwService, domain);
		if (AudioControl is IDisposable disposableAudio)
		{
			Disposables.Add(disposableAudio);
		}

		RoutingControl = ApplicationControlFactory.CreateRoutingControl(hwService, domain, this);
		if (RoutingControl is IDisposable disposableRouting)
		{
			Disposables.Add(disposableRouting);
		}

		TransportControl = ApplicationControlFactory.CreateTransportControl(hwService, domain, this);
		if (TransportControl is IDisposable disposableTransport)
		{
			Disposables.Add(disposableTransport);
		}

		LightingControl = ApplicationControlFactory.CreateLightingControl(hwService, domain, this);
		if (LightingControl is IDisposable disposableLighting)
		{
			Disposables.Add(disposableLighting);
		}

		InterfaceData = ApplicationControlFactory.CreateUserInterfaceData(domain);
		SubscribeEvents();
	}

	/// <inheritdoc/>
	public event EventHandler? SystemStateChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, bool>>? DisplayPowerChange;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, bool>>? DisplayBlankChange;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, bool>>? DisplayFreezeChange;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, bool>>? DisplayConnectChange;

	/// <inheritdoc />
	public event EventHandler<GenericSingleEventArgs<string>>? DisplayInputChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, int>>? EndpointRelayChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, bool>>? EndpointConnectionChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? RouteChanged;
	
	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? VideoInputSyncChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? AudioOutputRouteChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? RouterConnectChange;
	
	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, string>>? AvIpEndpointConnectionChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? AudioOutputLevelChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? AudioOutputMuteChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? AudioInputLevelChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? AudioInputMuteChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, string>>? AudioZoneEnableChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? AudioDspConnectionStatusChanged;
	
	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? AudioDeviceRedundancyChanged;
	
	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? AudioDeviceBackupConnectionChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, string>>? LightingLoadLevelChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? LightingSceneChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, bool>>? LightingControlConnectionChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, bool>>? BlurayConnectionChanged;
	
	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, bool>>? CableBoxConnectionChanged;
	
	/// <inheritdoc/>
	public event EventHandler? GlobalVideoBlankChanged;

	/// <inheritdoc/>
	public event EventHandler? GlobalVideoFreezeChanged;

	/// <inheritdoc/>
	public bool CurrentSystemState => SystemPowerControl.CurrentSystemState;

	/// <inheritdoc/>
	public bool AutoShutdownEnabled => SystemPowerControl.AutoShutdownEnabled;

	/// <inheritdoc/>
	public bool AvIpRouterExists => RoutingControl is IAvIpMatrixApp { AvIpRouterExists: true };

	/// <inheritdoc/>
	public void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}

	/// <inheritdoc/>
	public virtual ReadOnlyCollection<UserInterfaceDataContainer> GetAllUserInterfaces()
	{
		return new ReadOnlyCollection<UserInterfaceDataContainer>(InterfaceData);
	}

	/// <inheritdoc/>
	public virtual void UpdateUserInterfaceConnectionStatus(string id, bool connectionStatus)
	{
		var ui = InterfaceData.FirstOrDefault(x => x.Id.Equals(id));
		if (ui == null) return;
		ui.IsOnline = connectionStatus;
	}

	/// <inheritdoc/>
	public virtual UserInterfaceDataContainer GetFusionInterface()
	{
		return new UserInterfaceDataContainer(
			Domain.Fusion.GUID,
			Domain.Fusion.RoomName,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			Domain.Fusion.IpId,
			[]);
	}

	/// <inheritdoc/>
	public virtual RoomInfoContainer GetRoomInfo()
	{
		return new RoomInfoContainer(
			Domain.RoomInfo.Id,
			Domain.RoomInfo.RoomName,
			Domain.RoomInfo.HelpContact,
			Domain.RoomInfo.SystemType
		)
		{
			PresentationServiceClass = Domain.RoomInfo.Logic.PresentationServiceClass,
			PresentationServiceLibrary = Domain.RoomInfo.Logic.PresentationServiceLibrary,
		};
	}

	/// <inheritdoc/>
	public virtual void SetActive() => SystemPowerControl.SetActive();

	/// <inheritdoc/>
	public virtual void SetStandby() => SystemPowerControl.SetStandby();

	/// <inheritdoc/>
	public virtual void AutoShutdownEnable() => SystemPowerControl.AutoShutdownEnable();

	/// <inheritdoc/>
	public virtual void AutoShutdownDisable() => SystemPowerControl.AutoShutdownDisable();

	/// <inheritdoc/>
	public virtual void SetAutoShutdownTime(int hour, int minute) => SystemPowerControl.SetAutoShutdownTime(hour, minute);

	/// <inheritdoc/>
	public virtual void SetDisplayPower(string id, bool newState) => DisplayControl.SetDisplayPower(id, newState);

	/// <inheritdoc/>
	public virtual bool DisplayPowerQuery(string id) => DisplayControl.DisplayPowerQuery(id);

	/// <inheritdoc/>
	public virtual void SetDisplayBlank(string id, bool newState) => DisplayControl.SetDisplayBlank(id, newState);

	/// <inheritdoc/>
	public virtual bool DisplayBlankQuery(string id) => DisplayControl.DisplayBlankQuery(id);

	/// <inheritdoc/>
	public virtual void SetDisplayFreeze(string id, bool state) => DisplayControl.SetDisplayFreeze(id, state);

	/// <inheritdoc/>
	public virtual bool DisplayFreezeQuery(string id) => DisplayControl.DisplayFreezeQuery(id);

	/// <inheritdoc/>
	public virtual void RaiseScreen(string displayId) => DisplayControl.RaiseScreen(displayId);

	/// <inheritdoc/>
	public virtual void LowerScreen(string displayId) => DisplayControl.LowerScreen(displayId);

	/// <inheritdoc/>
	public virtual void SetInputLectern(string displayId) => DisplayControl.SetInputLectern(displayId);

	/// <inheritdoc/>
	public virtual void SetInputStation(string displayId) => DisplayControl.SetInputStation(displayId);

	/// <inheritdoc/>
	public void SetDisplayChannelDown(string displayId) => DisplayControl.SetDisplayChannelDown(displayId);

	/// <inheritdoc/>
	public void SetDisplayChannelUp(string displayId) => DisplayControl.SetDisplayChannelUp(displayId);

	/// <inheritdoc/>
	public virtual bool DisplayInputLecternQuery(string displayId) => DisplayControl.DisplayInputLecternQuery(displayId);

	/// <inheritdoc/>
	public virtual bool DisplayInputStationQuery(string displayId) => DisplayControl.DisplayInputStationQuery(displayId);

	/// <inheritdoc/>
	public virtual ReadOnlyCollection<DisplayInfoContainer> GetAllDisplayInfo() => DisplayControl.GetAllDisplayInfo();

	/// <inheritdoc/>
	public List<InfoContainer> GetAllEndpoints() => EndpointControl.GetAllEndpoints();
	
	/// <inheritdoc/>
	public InfoContainer GetEndpoint(string id) => EndpointControl.GetEndpoint(id);
	
	/// <inheritdoc/>
	public virtual void PulseEndpointRelay(string id, int index, int timeMs) => EndpointControl.PulseEndpointRelay(id, index, timeMs);

	/// <inheritdoc/>
	public virtual void LatchRelayClosed(string id, int index) => EndpointControl.LatchRelayClosed(id, index);

	/// <inheritdoc/>
	public virtual void LatchRelayOpen(string id, int index) => EndpointControl.LatchRelayOpen(id, index);

	/// <inheritdoc/>
	public virtual ReadOnlyCollection<AudioChannelInfoContainer> GetAudioInputChannels() => AudioControl.GetAudioInputChannels();

	/// <inheritdoc/>
	public virtual ReadOnlyCollection<AudioChannelInfoContainer> GetAudioOutputChannels() => AudioControl.GetAudioOutputChannels();

	/// <inheritdoc/>
	public virtual ReadOnlyCollection<DspInfoContainer> GetAllAudioDspDevices() => AudioControl.GetAllAudioDspDevices();

	/// <inheritdoc/>
	public IReadOnlyCollection<RedundantDeviceInfoContainer> GetAllRedundantAudioDevices()
	{
		return AudioControl is IAudioRedundancyApp redundancyApp ? redundancyApp.GetAllRedundantAudioDevices() : [];
	}

	/// <inheritdoc/>
	public RedundantDeviceInfoContainer? GetRedundantAudioDevice(string id)
	{
		return AudioControl is IAudioRedundancyApp redundancyApp
			? redundancyApp.GetRedundantAudioDevice(id)
			: null;
	}
	
	/// <inheritdoc/>
	public virtual bool QueryAudioDspConnectionStatus(string id) => AudioControl.QueryAudioDspConnectionStatus(id);

	/// <inheritdoc/>
	public virtual int QueryAudioInputLevel(string id) => AudioControl.QueryAudioInputLevel(id);

	/// <inheritdoc/>
	public virtual int QueryAudioOutputLevel(string id) => AudioControl.QueryAudioOutputLevel(id);

	/// <inheritdoc/>
	public virtual bool QueryAudioInputMute(string id) => AudioControl.QueryAudioInputMute(id);

	/// <inheritdoc/>
	public virtual bool QueryAudioOutputMute(string id) => AudioControl.QueryAudioOutputMute(id);

	/// <inheritdoc/>
	public virtual string QueryAudioOutputRoute(string id) => AudioControl.QueryAudioOutputRoute(id);

	/// <inheritdoc/>
	public virtual bool QueryAudioZoneState(string channelId, string zoneId) => AudioControl.QueryAudioZoneState(channelId, zoneId);

	/// <inheritdoc/>
	public virtual void SetAudioInputLevel(string id, int level) => AudioControl.SetAudioInputLevel(id, level);

	/// <inheritdoc/>
	public virtual void SetAudioInputMute(string id, bool mute) => AudioControl.SetAudioInputMute(id, mute);

	/// <inheritdoc/>
	public virtual void SetAudioOutputLevel(string id, int level) => AudioControl.SetAudioOutputLevel(id, level);

	/// <inheritdoc/>
	public virtual void SetAudioOutputMute(string id, bool mute) => AudioControl.SetAudioOutputMute(id, mute);

	/// <inheritdoc/>
	public virtual void SetAudioOutputRoute(string srcId, string destId) => AudioControl.SetAudioOutputRoute(srcId, destId);

	/// <inheritdoc/>
	public virtual void ToggleAudioZoneState(string channelId, string zoneId) => AudioControl.ToggleAudioZoneState(channelId, zoneId);

	/// <inheritdoc/>
	public void SetAudioZoneState(string channelId, string zoneId, bool state) => AudioControl.SetAudioZoneState(channelId, zoneId, state);

	/// <inheritdoc/>
	public ReadOnlyCollection<InfoContainer> QueryDspAudioPresets(string dspId)
	{
		return AudioControl is IAudioPresetApp pap
			? pap.QueryDspAudioPresets(dspId)
			: ReadOnlyCollection<InfoContainer>.Empty;
	}

	/// <inheritdoc/>
	public void RecallAudioPreset(string dspId, string presetId)
	{
		if (AudioControl is not IAudioPresetApp pap) return;
		pap.RecallAudioPreset(dspId,  presetId);
	}
	
	/// <inheritdoc/>
	public virtual bool QueryRouterConnectionStatus(string id) => RoutingControl.QueryRouterConnectionStatus(id);

	/// <inheritdoc/>
	public virtual ReadOnlyCollection<AvSourceInfoContainer> GetAllAvSources() => RoutingControl.GetAllAvSources();

	/// <inheritdoc/>
	public ReadOnlyCollection<AvIpEndpointInfoContainer> GetAllAvIpEndpoints()
	{
		return RoutingControl is not IAvIpMatrixApp avIpApp ?
			new ReadOnlyCollection<AvIpEndpointInfoContainer>([])
			: avIpApp.GetAllAvIpEndpoints();
	}

	/// <inheritdoc/>
	public bool TryGetAvIpEndpointInfoContainer(string id, out AvIpEndpointInfoContainer deviceInfo)
	{
		if (RoutingControl is not IAvIpMatrixApp avIpApp)
		{
			deviceInfo = AvIpEndpointInfoContainer.EmptyAvIpEndpoint;
			return false;
		}
		
		var result = avIpApp.TryGetAvIpEndpointInfoContainer(id, out var info);
		deviceInfo = info;
		return result;
	}
	
	/// <inheritdoc/>
	public virtual ReadOnlyCollection<InfoContainer> GetAllAvDestinations() => RoutingControl.GetAllAvDestinations();

	/// <inheritdoc/>
	public virtual ReadOnlyCollection<InfoContainer> GetAllAvRouters() => RoutingControl.GetAllAvRouters();

	/// <inheritdoc/>
	public virtual void MakeRoute(string inputId, string outputId) => RoutingControl.MakeRoute(inputId, outputId);

	/// <inheritdoc/>
	public virtual void RouteToAll(string inputId) => RoutingControl.RouteToAll(inputId);

	/// <inheritdoc/>
	public virtual void ReportGraph() => RoutingControl.ReportGraph();

	/// <inheritdoc/>
	public bool QueryVideoInputSyncStatus(string id) => RoutingControl.QueryVideoInputSyncStatus(id);

	/// <inheritdoc/>
	public virtual AvSourceInfoContainer QueryCurrentRoute(string outputId) => RoutingControl.QueryCurrentRoute(outputId);

	/// <inheritdoc/>
	public virtual void SetGlobalVideoFreeze(bool state)
	{
		if (UseAvrMuteFreeze)
		{
			SetAvrVideoFreeze(state);
		}
		else
		{
			foreach (var displayInfo in DisplayControl.GetAllDisplayInfo())
			{
				DisplayControl.SetDisplayFreeze(displayInfo.Id, state);
			}
		}
	}

	/// <inheritdoc/>
	public virtual bool QueryGlobalVideoBlank()
	{
		var result = false;

		if (UseAvrMuteFreeze)
		{
			foreach (var avr in HwService.AvSwitchers.GetAllDevices())
			{
				if (avr is IVideoBlankDevice videoApp)
				{
					result = videoApp.BlankState;
				}
			}
		}
		else
		{
			foreach (var display in HwService.Displays.GetAllDevices())
			{
				if (display is IVideoBlankDevice videoControllable)
				{
					result = videoControllable.BlankState;
				}
			}
		}

		return result;
	}

	/// <inheritdoc/>
	public virtual bool QueryGlobalVideoFreeze()
	{
		var result = false;
		if (UseAvrMuteFreeze)
		{
			foreach (var avr in HwService.AvSwitchers.GetAllDevices())
			{
				if (avr is IVideoFreezeDevice videoControllable)
				{
					result = videoControllable.FreezeState;
				}
			}
		}
		else
		{
			foreach (var display in HwService.Displays.GetAllDevices())
			{
				if (display is IVideoFreezeDevice videoControllable)
				{
					result = videoControllable.FreezeState;
				}
			}
		}

		return result;
	}

	/// <inheritdoc/>
	public virtual void SetGlobalVideoBlank(bool state)
	{
		if (UseAvrMuteFreeze)
		{
			SetAvrVideoBlank(state);
		}
		else
		{
			foreach (var displayInfo in DisplayControl.GetAllDisplayInfo())
			{
				DisplayControl.SetDisplayBlank(displayInfo.Id, state);
			}
		}
	}

	/// <inheritdoc/>
	public virtual ReadOnlyCollection<TransportInfoContainer> GetAllCableBoxes() =>
		TransportControl.GetAllCableBoxes();

	/// <inheritdoc />
	public ReadOnlyCollection<TransportInfoContainer> GetAllBlurays() => TransportControl.GetAllBlurays();

	/// <inheritdoc />
	public TransportInfoContainer GetBluray(string id) =>  TransportControl.GetBluray(id);

	/// <inheritdoc />
	public TransportInfoContainer GetCableBox(string id) => TransportControl.GetCableBox(id);

	/// <inheritdoc/>
	public virtual void TransportPowerOn(string id) => TransportControl.TransportPowerOn(id);

	/// <inheritdoc/>
	public virtual void TransportPowerOff(string id) => TransportControl.TransportPowerOff(id);

	/// <inheritdoc/>
	public virtual void TransportPowerToggle(string id) => TransportControl.TransportPowerToggle(id);

	/// <inheritdoc/>
	public virtual void TransportDial(string id, string channel) => TransportControl.TransportDial(id, channel);

	/// <inheritdoc/>
	public virtual void TransportDialFavorite(string id, string favId) => TransportControl.TransportDialFavorite(id, favId);

	/// <inheritdoc/>
	public virtual void TransportDash(string id) => TransportControl.TransportDash(id);

	/// <inheritdoc/>
	public virtual void TransportChannelUp(string id) => TransportControl.TransportChannelUp(id);

	/// <inheritdoc/>
	public virtual void TransportChannelDown(string id) => TransportControl.TransportChannelDown(id);

	/// <inheritdoc/>
	public virtual void TransportPageUp(string id) => TransportControl.TransportPageUp(id);

	/// <inheritdoc/>
	public virtual void TransportPageDown(string id) => TransportControl.TransportPageDown(id);

	/// <inheritdoc/>
	public virtual void TransportGuide(string id) => TransportControl.TransportGuide(id);

	/// <inheritdoc/>
	public virtual void TransportMenu(string id) => TransportControl.TransportMenu(id);

	/// <inheritdoc/>
	public virtual void TransportInfo(string id) => TransportControl.TransportInfo(id);

	/// <inheritdoc/>
	public virtual void TransportExit(string id) => TransportControl.TransportExit(id);

	/// <inheritdoc/>
	public virtual void TransportBack(string id) => TransportControl.TransportBack(id);

	/// <inheritdoc/>
	public virtual void TransportPlay(string id) => TransportControl.TransportPlay(id);

	/// <inheritdoc/>
	public virtual void TransportPause(string id) => TransportControl.TransportPause(id);

	/// <inheritdoc/>
	public virtual void TransportStop(string id) => TransportControl.TransportStop(id);

	/// <inheritdoc/>
	public virtual void TransportRecord(string id) => TransportControl.TransportRecord(id);

	/// <inheritdoc/>
	public virtual void TransportScanForward(string id) => TransportControl.TransportScanForward(id);

	/// <inheritdoc/>
	public virtual void TransportScanReverse(string id) => TransportControl.TransportScanReverse(id);

	/// <inheritdoc/>
	public virtual void TransportSkipForward(string id) => TransportControl.TransportSkipForward(id);

	/// <inheritdoc />
	public void TransportEject(string deviceId) => TransportControl.TransportEject(deviceId);

	/// <inheritdoc/>
	public virtual void TransportSelect(string id) => TransportControl.TransportSelect(id);

	/// <inheritdoc/>
	public virtual void TransportSkipReverse(string id) => TransportControl.TransportSkipReverse(id);

	/// <inheritdoc/>
	public virtual void TransportNavUp(string id) => TransportControl.TransportNavUp(id);

	/// <inheritdoc/>
	public virtual void TransportNavDown(string id) => TransportControl.TransportNavDown(id);

	/// <inheritdoc/>
	public virtual void TransportNavLeft(string id) => TransportControl.TransportNavLeft(id);

	/// <inheritdoc/>
	public virtual void TransportNavRight(string id) => TransportControl.TransportNavRight(id);

	/// <inheritdoc/>
	public virtual void TransportRed(string id) => TransportControl.TransportRed(id);

	/// <inheritdoc/>
	public virtual void TransportGreen(string id) => TransportControl.TransportGreen(id);

	/// <inheritdoc/>
	public virtual void TransportYellow(string id) => TransportControl.TransportYellow(id);

	/// <inheritdoc/>
	public virtual void TransportBlue(string id) => TransportControl.TransportBlue(id);

	/// <inheritdoc/>
	public virtual void RecallLightingScene(string deviceId, string sceneId) { LightingControl.RecallLightingScene(deviceId, sceneId); }

	/// <inheritdoc/>
	public virtual void SetLightingLoad(string deviceId, string sceneId, int level) { LightingControl.SetLightingLoad(deviceId, sceneId, level); }

	/// <inheritdoc/>
	public virtual string GetActiveScene(string deviceId) { return LightingControl.GetActiveScene(deviceId); }

	/// <inheritdoc/>
	public virtual ReadOnlyCollection<LightingControlInfoContainer> GetAllLightingDeviceInfo() { return LightingControl.GetAllLightingDeviceInfo(); }

	/// <inheritdoc/>
	public virtual int GetZoneLoad(string deviceId, string zoneId) { return LightingControl.GetZoneLoad(deviceId, zoneId); }

	/// <summary>
	/// Dispose all objects in <see cref="Disposables"/>.
	/// </summary>
	/// <param name="disposing"></param>
	protected virtual void Dispose(bool disposing)
	{
		if (_disposed) return;
		if (disposing)
		{
			foreach (var item in Disposables)
			{
				item.Dispose();
			}

			Disposables.Clear();
		}

		_disposed = true;
	}

	/// <summary>
	/// recalls any startup or shutdown DSP presets that exist in the system configuration.
	/// </summary>
	protected virtual void HandleStartupShutdownPresets()
	{
		Logger.Debug(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(ApplicationService),
			"HandleStartupShutdownPreset()");
		
		if (AudioControl is not IAudioPresetApp presetApp)
		{
			return;
		}

		var presetId = SystemPowerControl.CurrentSystemState ? "STARTUP" : "SHUTDOWN";
		foreach (var dspInfo in AudioControl.GetAllAudioDspDevices())
		{
			var allPresets = presetApp.QueryDspAudioPresets(dspInfo.Id);
			var startupInfo = allPresets.FirstOrDefault(
				x => x.Id.ToUpper().Equals(presetId, StringComparison.InvariantCulture)
			);

			if (startupInfo == null) continue;
			
			Logger.Debug(
				LogServiceTypes.Application,
				LogDeviceTypes.Dsp,
				nameof(ApplicationService),
				$"Recalling preset {startupInfo.Id} on {dspInfo.Id}");
			
			presetApp.RecallAudioPreset(dspInfo.Id, startupInfo.Id);
		}
	}
	
	/// <summary>
	/// Trigger any startup or shutdown lighting presets if they exist in the system configuration.
	/// </summary>
	protected virtual void HandleLightingStartupShutdown()
	{
		foreach (var control in LightingControl.GetAllLightingDeviceInfo())
		{
			if (SystemPowerControl.CurrentSystemState && !string.IsNullOrEmpty(control.StartupSceneId))
			{
				LightingControl.RecallLightingScene(control.Id, control.StartupSceneId);
			}
			else if (!SystemPowerControl.CurrentSystemState && !string.IsNullOrEmpty(control.ShutdownSceneId))
			{
				LightingControl.RecallLightingScene(control.Id, control.ShutdownSceneId);
			}
		}
	}

	/// <summary>
	/// Triggers any AV routes flagged for the startup or shutdown events. Also recalls <see cref="HandleStartupShutdownPresets"/>
	/// and <see cref="HandleLightingStartupShutdown"/>.
	/// </summary>
	protected virtual void OnSystemChange()
	{
		// set default routing for all destinations in the system
		const string startupPrefix = "startup-";
		foreach (var destination in RoutingControl.GetAllAvDestinations())
		{
			var startupTag = destination.Tags.FirstOrDefault(t =>
				t.StartsWith(startupPrefix, StringComparison.OrdinalIgnoreCase) &&
				t.Length > startupPrefix.Length &&
				t[startupPrefix.Length..].All(char.IsLetterOrDigit));

			var sourceId = startupTag != null
				? startupTag[startupPrefix.Length..]
				: Domain.RoutingInfo.StartupSource;

			RoutingControl.MakeRoute(sourceId, destination.Id);
		}

		// set display power and screen based on current system state
		foreach (var display in HwService.Displays.GetAllDevices())
		{
			if (SystemPowerControl.CurrentSystemState)
				display.PowerOn();
			else
				display.PowerOff();

			var data = Domain.Displays.FirstOrDefault(x => x.Id == display.Id);
			if (data is not { HasScreen: true } || string.IsNullOrEmpty(data.RelayController)) continue;

			var endpoint = HwService.Endpoints.GetDevice(data.RelayController);
			if (endpoint is IRelayDevice relayDev)
			{
				relayDev.PulseRelay(
					SystemPowerControl.CurrentSystemState ? data.ScreenDownRelay : data.ScreenUpRelay,
					1800);
			}
		}

		// set lighting and audio presets if they exist
		HandleStartupShutdownPresets();
		HandleLightingStartupShutdown();
	}

	/// <summary>
	/// Subscribe to all display control events.
	/// </summary>
	protected virtual void SubscribeToDisplayEvents()
	{
		DisplayControl.DisplayBlankChange += (_, evt) =>
		{
			var handler = DisplayBlankChange;
			handler?.Invoke(this, evt);

			if (!UseAvrMuteFreeze)
			{
				var globalHandler = GlobalVideoBlankChanged;
				globalHandler?.Invoke(this, EventArgs.Empty);
			}
		};

		DisplayControl.DisplayConnectChange += (_, evt) =>
		{
			var handler = DisplayConnectChange;
			handler?.Invoke(this, evt);
		};

		DisplayControl.DisplayFreezeChange += (_, evt) =>
		{
			var handler = DisplayFreezeChange;
			handler?.Invoke(this, evt);

			if (!UseAvrMuteFreeze)
			{
				var globalHandler = GlobalVideoFreezeChanged;
				globalHandler?.Invoke(this, EventArgs.Empty);
			}
		};

		DisplayControl.DisplayPowerChange += (_, evt) =>
		{
			var handler = DisplayPowerChange;
			handler?.Invoke(this, evt);
		};

		DisplayControl.DisplayInputChanged += (_, evt) =>
		{
			var handler = DisplayInputChanged;
			handler?.Invoke(this, evt);
		};
	}

	/// <summary>
	/// subscribe to all IO endpoint change events.
	/// </summary>
	protected virtual void SubscribeToEndpointEvents()
	{
		EndpointControl.EndpointConnectionChanged += (_, evt) =>
		{
			var handler = EndpointConnectionChanged;
			handler?.Invoke(this, evt);
		};

		EndpointControl.EndpointRelayChanged += (_, evt) =>
		{
			var handler = EndpointRelayChanged;
			handler?.Invoke(this, evt);
		};
	}

	/// <summary>
	/// Subscribes to all Blu-ray and Cable TV connection events.
	/// </summary>
	protected virtual void SubscribeToTransportEvents()
	{
		TransportControl.BlurayConnectionChanged +=  (_, evt) => BlurayConnectionChanged?.Invoke(this, evt);
		TransportControl.CableBoxConnectionChanged += (_, evt) => CableBoxConnectionChanged?.Invoke(this, evt);
	}

	/// <summary>
	/// Subscribe to all audio control related events.
	/// </summary>
	protected virtual void SubscribeToAudioEvents()
	{
		AudioControl.AudioDspConnectionStatusChanged += (_, evt) =>
		{
			var handler = AudioDspConnectionStatusChanged;
			handler?.Invoke(this, evt);
		};

		AudioControl.AudioInputLevelChanged += (_, evt) =>
		{
			var handler = AudioInputLevelChanged;
			handler?.Invoke(this, evt);
		};

		AudioControl.AudioInputMuteChanged += (_, evt) =>
		{
			var handler = AudioInputMuteChanged;
			handler?.Invoke(this, evt);
		};

		AudioControl.AudioOutputLevelChanged += (_, evt) =>
		{
			var handler = AudioOutputLevelChanged;
			handler?.Invoke(this, evt);
		};

		AudioControl.AudioOutputMuteChanged += (_, evt) =>
		{
			var handler = AudioOutputMuteChanged;
			handler?.Invoke(this, evt);
		};

		AudioControl.AudioOutputRouteChanged += OnAudioRouteChange;
		AudioControl.AudioZoneEnableChanged += (_, evt) =>
		{
			var handler = AudioZoneEnableChanged;
			handler?.Invoke(this, evt);
		};

		if (AudioControl is IAudioRedundancyApp audioRedundancyApp)
		{
			audioRedundancyApp.AudioDeviceRedundancyChanged += OnAudioDeviceRedundancyChanged;
			audioRedundancyApp.AudioDeviceBackupConnectionChanged += OnAudioDeviceBackupConnectionChanged;
		}
	}

	/// <summary>
	/// Subscribe to all video routing control events.
	/// </summary>
	protected virtual void SubscribeToVideoEvents()
	{
		RoutingControl.RouterConnectChange += (_, evt) =>
		{
			var handler = RouterConnectChange;
			handler?.Invoke(this, evt);
		};

		if (RoutingControl is IAvIpMatrixApp avIpApp)
		{
			avIpApp.AvIpEndpointConnectionChanged += OnAvIpEndpointStatusChanged;
		}
		
		RoutingControl.RouteChanged += OnRoutingControlRouteChange;
		RoutingControl.VideoInputSyncChanged += (_, args) =>
		{
			var handler = VideoInputSyncChanged;
			handler?.Invoke(this, args);
		};

		foreach (var avr in HwService.AvSwitchers.GetAllDevices())
		{
			if (avr is IVideoBlankDevice avrVideo)
			{
				avrVideo.VideoBlankChanged += (_, _) =>
				{
					var temp = GlobalVideoBlankChanged;
					temp?.Invoke(this, EventArgs.Empty);
				};
				
				UseAvrMuteFreeze = true;
			}

			if (avr is IVideoFreezeDevice freezable)
			{
				freezable.VideoFreezeChanged += (_, _) =>
				{
					var temp = GlobalVideoFreezeChanged;
					temp?.Invoke(this, EventArgs.Empty);
				};
			}
		}
	}

	/// <summary>
	/// Subscribe to all lighting control events.
	/// </summary>
	protected virtual void SubscribeToLightingEvents()
	{
		LightingControl.LightingLoadLevelChanged += (_, evt) =>
		{
			var handler = LightingLoadLevelChanged;
			handler?.Invoke(this, evt);
		};

		LightingControl.LightingSceneChanged += (_, evt) =>
		{
			var handler = LightingSceneChanged;
			handler?.Invoke(this, evt);
		};

		LightingControl.LightingControlConnectionChanged += (_, evt) =>
		{
			var handler = LightingControlConnectionChanged;
			handler?.Invoke(this, evt);
		};
	}

	/// <summary>
	/// subscribes to all events triggered by the internal subject-specific control objects.
	/// </summary>
	protected virtual void SubscribeEvents()
	{
		SystemPowerControl.SystemStateChanged += (_, evt) =>
		{
			var handler = SystemStateChanged;
			handler?.Invoke(this, evt);
			OnSystemChange();
		};
		
		SubscribeToDisplayEvents();
		SubscribeToEndpointEvents();
		SubscribeToTransportEvents();
		SubscribeToAudioEvents();
		SubscribeToVideoEvents();
		SubscribeToLightingEvents();
	}

	private void OnAudioDeviceBackupConnectionChanged(object? sender, GenericSingleEventArgs<string> e)
	{
		var temp = AudioDeviceBackupConnectionChanged;
		temp?.Invoke(this, e);
	}

	private void OnAudioDeviceRedundancyChanged(object? sender, GenericSingleEventArgs<string> e)
	{
		var temp = AudioDeviceRedundancyChanged;
		temp?.Invoke(this, e);
	}

	/// <summary>
	/// Event handler for when the audio control component indicates a route was changed.
	/// </summary>
	/// <param name="sender">The audio component that triggered the change</param>
	/// <param name="args">Arg1 = ID of the destination that changed.</param>
	protected virtual void OnAudioRouteChange(object? sender, GenericSingleEventArgs<string> args)
	{
		var handler = AudioOutputRouteChanged;
		handler?.Invoke(this, args);
	}

	/// <summary>
	/// Event handler for when the routing control component indicates a route was changed.
	/// </summary>
	/// <param name="sender">The RoutingComponent that triggered the change</param>
	/// <param name="args">Arg1 = ID of the destination that changed.</param>
	protected virtual void OnRoutingControlRouteChange(object? sender, GenericSingleEventArgs<string> args)
	{
		var handler = RouteChanged;
		handler?.Invoke(this, args);
	}

	/// <summary>
	/// captures any Av over IP endpoint connection changes and broadcasts the event to subscribers.<br/>
	/// Event args:<br/>
	/// Args.Arg1 = AVR id, Args.Arg2 = endpoint id.
	/// </summary>
	protected virtual void OnAvIpEndpointStatusChanged(object? sender, GenericDualEventArgs<string, string> args)
	{
		var temp = AvIpEndpointConnectionChanged;
		temp?.Invoke(this, args);
	}

	/// <summary>
	/// Iterate through all AVRs in the system configuration and set their video freeze state to the given value, if
	/// they support this feature.
	/// </summary>
	/// <param name="state">true = freeze active, false = freeze inactive.</param>
	protected virtual void SetAvrVideoFreeze(bool state)
	{
		foreach (var avr in HwService.AvSwitchers.GetAllDevices())
		{
			if (avr is IVideoFreezeDevice avrVideo)
			{
				if (state)
				{
					avrVideo.FreezeOn();
				}
				else
				{
					avrVideo.FreezeOff();
				}

			}
		}
	}

	/// <summary>
	/// Iterate through all AVRs in the system configuration and set their video blank state to the given value, if
	/// they support this feature.
	/// </summary>
	/// <param name="state">true = blank active, false = blank inactive.</param>
	protected virtual void SetAvrVideoBlank(bool state)
	{
		foreach (var avr in HwService.AvSwitchers.GetAllDevices())
		{
			if (avr is not IVideoBlankDevice avrVideo) continue;
			if (state)
			{
				avrVideo.VideoBlankOn();
			}
			else
			{
				avrVideo.VideoBlankOff();
			}
		}
	}

	/// <summary>
	/// Allows child classes to notify subscribers of a system state change. This should be used when
	/// overriding the core state management logic of SystemPowerControl.
	/// </summary>
	protected void NotifySystemStateChanged()
	{
		SystemStateChanged?.Invoke(this, EventArgs.Empty);
	}

	/// <summary>
	/// Allows child classes to notify subscribers of a custom display online/offline event
	/// </summary>
	/// <param name="args">args.Arg1 should be the device id, args.Arg2 should be the new state.</param>
	protected void NotifyDisplayConnectionChange(GenericDualEventArgs<string, bool> args)
	{
		DisplayConnectChange?.Invoke(this, args);
	}

	/// <summary>
	/// Allows child classes to notify subscribers of a custom display power event
	/// </summary>
	/// <param name="args">args.Arg1 should be the device id, args.Arg2 should be the new state.</param>
	protected void NotifyDisplayPowerChange(GenericDualEventArgs<string, bool> args)
	{
		DisplayPowerChange?.Invoke(this, args);
	}

	/// <summary>
	/// Allows child classes to notify subscribers of a custom display video freeze event
	/// </summary>
	/// <param name="args">args.Arg1 should be the device id, args.Arg2 should be the new state.</param>
	protected void NotifyDisplayFreezeChange(GenericDualEventArgs<string, bool> args)
	{
		DisplayFreezeChange?.Invoke(this, args);
	}

	/// <summary>
	/// Allows child classes to notify subscribers of a custom display video blank event
	/// </summary>
	/// <param name="args">args.Arg should be the device id.</param>
	protected void NotifyDisplayBlankChange(GenericDualEventArgs<string, bool> args)
	{
		DisplayBlankChange?.Invoke(this, args);
	}

	/// <summary>
	/// Allows child classes to notify subscribers of a custom display volume event
	/// </summary>
	/// <param name="args">args.Arg should be the device id.</param>
	protected void NotifyInputLevelChange(GenericSingleEventArgs<string> args)
	{
		AudioInputLevelChanged?.Invoke(this, args);
	}

	/// <summary>
	/// Allows child classes to notify subscribers of a custom display volume mute event.
	/// </summary>
	/// <param name="args">args.Arg should be the device id.</param>
	protected void NotifyInputMuteChange(GenericSingleEventArgs<string> args)
	{
		AudioInputMuteChanged?.Invoke(this, args);
	}
}
