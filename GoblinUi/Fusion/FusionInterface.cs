using Crestron.SimplSharpPro;
using Crestron.SimplSharpPro.Fusion;
using goblin_tools.GenericEventArgs;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinUi.Fusion.DeviceUse;
using GoblinUi.Fusion.ErrorManagement;

namespace GoblinUi.Fusion;

/// <summary>
/// Class for handling the connection with the Fusion remote monitoring server.
/// </summary>
public class FusionInterface : IFusionInterface
{
	private const string PcTag = "pc";
	private const string VgaTag = "vga";
	private const string HdmiTag = "hdmi";
	private const string PodiumTag = "podium";
	private const string OtherMicTag = "other";

	private readonly Dictionary<uint, Action<bool>> _userBoolSigHandlers;
	private readonly List<FusionDeviceData> _sources;
	private readonly List<FusionDeviceData> _mics;
	private readonly FusionRoom _fusion;
	private readonly FusionDeviceUse _useTracker;
	private readonly FusionErrorManager _errorManager;
	private bool _disposed;

	/// <summary>
	/// Creates a new instance of <see cref="FusionInterface"/>.
	/// </summary>
	/// <param name="ipId">The Crestron IP-ID used to connect with the server.</param>
	/// <param name="control">The entry-point control system object.</param>
	/// <param name="name">The room name that will be displayed in Fusion.</param>
	/// <param name="guid">The unique GUID used to identify this program during auto-discovery.</param>
	public FusionInterface(uint ipId, CrestronControlSystem control, string name, string guid)
	{
		_fusion = new FusionRoom(ipId, control, name, guid);
		_useTracker = new FusionDeviceUse(_fusion);
		_errorManager = new FusionErrorManager(_fusion);
		_sources = [];
		_mics = [];
		_userBoolSigHandlers = new()
		{
			{ (uint)FusionBooleanJoins.VideoMute, VideoBlankHandler},
			{ (uint)FusionBooleanJoins.VideoFreeze, VideoFreezeHandler },
			{ (uint)FusionBooleanJoins.SelectPc, PcSelectHandler },
			{ (uint)FusionBooleanJoins.SelectVga, VgaSelectHandler },
			{ (uint)FusionBooleanJoins.SelectHdmi, HdmiSelectHandler },
			{ (uint)FusionBooleanJoins.VolumeMute, ToggleProgramMuteHandler },
			{ (uint)FusionBooleanJoins.PodiumMute, TogglePodiumMuteHandler },
			{ (uint)FusionBooleanJoins.MicMute, ToggleMicMuteHandler },
		};
	}

	/// <summary>
	/// Finalizer for <see cref="FusionInterface"/>.
	/// </summary>
	~FusionInterface()
	{
		Dispose(false);
	}

	/// <inheritdoc/>
	public event EventHandler<EventArgs>? OnlineStatusChanged;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<bool>>? SystemStateChangeRequested;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<bool>>? DisplayPowerChangeRequested;

	/// <inheritdoc/>
	public event EventHandler<EventArgs>? AudioMuteChangeRequested;

	/// <inheritdoc/>
	public event EventHandler<EventArgs>? DisplayBlankChangeRequested;

	/// <inheritdoc/>
	public event EventHandler<EventArgs>? DisplayFreezeChangeRequested;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<uint>>? ProgramAudioChangeRequested;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? MicMuteChangeRequested;

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? SourceSelectRequested;

	/// <inheritdoc/>
	public bool IsOnline => _fusion.IsOnline;

	/// <inheritdoc/>
	public void Initialize()
	{
		_fusion.AddSig(eSigType.Bool, (uint)FusionBooleanJoins.VideoMute, "Video Mute", eSigIoMask.InputOutputSig);
		_fusion.AddSig(eSigType.Bool, (uint)FusionBooleanJoins.VideoFreeze, "Video Freeze", eSigIoMask.InputOutputSig);
		_fusion.AddSig(eSigType.Bool, (uint)FusionBooleanJoins.SelectHdmi, "Select HDMI", eSigIoMask.InputOutputSig);
		_fusion.AddSig(eSigType.Bool, (uint)FusionBooleanJoins.PodiumMute, "Podium Mute", eSigIoMask.InputOutputSig);
		_fusion.AddSig(eSigType.Bool, (uint)FusionBooleanJoins.VolumeMute, "Volume Mute", eSigIoMask.InputOutputSig);
		_fusion.AddSig(eSigType.Bool, (uint)FusionBooleanJoins.MicMute, "Mic Mute", eSigIoMask.InputOutputSig);
		_fusion.AddSig(eSigType.Bool, (uint)FusionBooleanJoins.SelectPc, "Select PC", eSigIoMask.InputOutputSig);
		_fusion.AddSig(eSigType.Bool, (uint)FusionBooleanJoins.SelectVga, "Select VGA", eSigIoMask.InputOutputSig);
		_fusion.AddSig(eSigType.UShort, (uint)FusionUshortJoins.AudioLevel, "Audio Levels", eSigIoMask.InputOutputSig);
		_fusion.AddSig(eSigType.UShort, (uint)FusionUshortJoins.LampHours, "Lamp Hours", eSigIoMask.InputSigOnly);
		_fusion.OnlineStatusChange += FusionConnectionHandler;
		_fusion.FusionStateChange += FusionStateChangeHandler;

		FusionRVI.GenerateFileForAllFusionDevices();
		if (_fusion.Register() != eDeviceRegistrationUnRegistrationResponse.Success)
		{
			Logger.Error(
				LogServiceTypes.Presentation,
				LogDeviceTypes.UserInterface,
				nameof(FusionInterface),
				$"Failed to register connection: {_fusion.RegistrationFailureReason}");
		}
	}

	/// <inheritdoc/>
	public void UpdateSystemState(bool state)
	{
		_fusion.SystemPowerOn.InputSig.BoolValue = state;
	}

	/// <inheritdoc/>
	public void UpdateProgramAudioMute(bool state)
	{
		_fusion
			.UserDefinedBooleanSigDetails[(uint)FusionBooleanJoins.VolumeMute]!
			.InputSig.BoolValue = state;
	}

	/// <inheritdoc/>
	public void UpdateProgramAudioLevel(uint level)
	{
		_fusion
			.UserDefinedUShortSigDetails[(uint)FusionUshortJoins.AudioLevel]!
			.InputSig.UShortValue = (ushort)level;
	}

	/// <inheritdoc/>
	public void UpdateDisplayPower(bool state)
	{
		_fusion.DisplayPowerOn.InputSig.BoolValue = state;
	}

	/// <inheritdoc/>
	public void UpdateDisplayBlank(bool state)
	{
		_fusion
			.UserDefinedBooleanSigDetails[(ushort)FusionBooleanJoins.VideoMute]!
			.InputSig.BoolValue = state;
	}

	/// <inheritdoc/>
	public void UpdateDisplayFreeze(bool state)
	{
		_fusion
			.UserDefinedBooleanSigDetails[(ushort)FusionBooleanJoins.VideoFreeze]!
			.InputSig.BoolValue = state;
	}

	/// <inheritdoc/>
	public void UpdateMicMute(string id, bool state)
	{
		var found = _mics.FirstOrDefault(x => x.Id.Equals(id, StringComparison.InvariantCulture));
		if (found == null) return;
		var join = found.Tags.Contains(PodiumTag) ? (uint)FusionBooleanJoins.PodiumMute : (uint)FusionBooleanJoins.MicMute;
		_fusion.UserDefinedBooleanSigDetails[join]!.InputSig.BoolValue = state;
	}

	/// <inheritdoc/>
	public void UpdateSelectedSource(string id)
	{
		var found = _sources.FirstOrDefault(x => x.Id.Equals(id, StringComparison.InvariantCulture));
		if (found == null) return;

		_fusion.UserDefinedBooleanSigDetails[(uint)FusionBooleanJoins.SelectHdmi]!.InputSig.BoolValue = found.Tags.Contains(HdmiTag);
		_fusion.UserDefinedBooleanSigDetails[(uint)FusionBooleanJoins.SelectVga]!.InputSig.BoolValue = found.Tags.Contains(VgaTag);
		_fusion.UserDefinedBooleanSigDetails[(uint)FusionBooleanJoins.SelectPc]!.InputSig.BoolValue = found.Tags.Contains(PcTag);
	}

	/// <inheritdoc/>
	public void AddAvSource(string id, string label, string[] tags)
	{
		_sources.Add(new FusionDeviceData()
		{
			Id = id,
			Label = label,
			Tags = tags,
		});
	}

	/// <inheritdoc/>
	public void AddMicrophone(string id, string label, string[] tags)
	{
		_mics.Add(new FusionDeviceData()
		{
			Id = id,
			Label = label,
			Tags = tags,
		});
	}

	/// <inheritdoc/>
	public void AddDeviceToUseTracking(string id, string label)
	{
		_useTracker.AddDeviceToUseTracking(id, label);
	}

	/// <inheritdoc/>
	public void AddDisplayToUseTracking(string id, string label)
	{
		_useTracker.AddDisplayToUseTracking(id, label);
	}

	/// <inheritdoc/>
	public void StartDeviceUse(string id)
	{
		_useTracker.StartDeviceUse(id);
	}

	/// <inheritdoc/>
	public void StopDeviceUse(string id)
	{
		_useTracker.StopDeviceUse(id);
	}

	/// <inheritdoc/>
	public void StartDisplayUse(string id)
	{
		_useTracker.StartDisplayUse(id);
	}

	/// <inheritdoc/>
	public void StopDisplayUse(string id)
	{
		_useTracker.StopDisplayUse(id);
	}

	/// <inheritdoc/>
	public void AddOfflineDevice(string devId, string message)
	{
		_errorManager.AddOfflineDevice(devId, message);
	}

	/// <inheritdoc/>
	public void ClearOfflineDevice(string devId)
	{
		Logger.Debug(
			LogServiceTypes.Presentation,
			LogDeviceTypes.UserInterface,
			nameof(FusionInterface),
			$"ClearOfflineDevice({devId})"
			);

		_errorManager.ClearOfflineDevice(devId);
	}

	/// <inheritdoc/>
	public void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (_disposed) return;
		if (disposing)
		{
			_fusion.OnlineStatusChange -= FusionConnectionHandler;
			_fusion.FusionStateChange -= FusionStateChangeHandler;
			_fusion.RemoveAllSigs();
			_userBoolSigHandlers.Clear();
			_fusion.UnRegister();
		}

		_disposed = true;
	}

	private void FusionConnectionHandler(GenericBase device, OnlineOfflineEventArgs args)
	{
		Notify(OnlineStatusChanged);
	}

	private void FusionStateChangeHandler(FusionBase device, FusionStateEventArgs args)
	{
		switch (args.EventId)
		{
			case FusionEventIds.SystemPowerOnReceivedEventId:
				SystemStateOnReceived(args.UserConfiguredSigDetail);
				break;

			case FusionEventIds.SystemPowerOffReceivedEventId:
				SystemStateOffReceived(args.UserConfiguredSigDetail);
				break;

			case FusionEventIds.DisplayPowerOnReceivedEventId:
				DisplayPowerOnReceived(args.UserConfiguredSigDetail);
				break;

			case FusionEventIds.DisplayPowerOffReceivedEventId:
				DisplayPowerOffReceived(args.UserConfiguredSigDetail);
				break;

			case FusionEventIds.UserConfiguredBoolSigChangeEventId:
				HandleUserBoolSig(args.UserConfiguredSigDetail);
				break;

			case FusionEventIds.UserConfiguredUShortSigChangeEventId:
				HandleUserUshortSig(args.UserConfiguredSigDetail);
				break;
		}
	}

	private void Notify(EventHandler<EventArgs>? handler)
	{
		var temp = handler;
		temp?.Invoke(this, EventArgs.Empty);
	}

	private void Notify(EventHandler<GenericSingleEventArgs<bool>>? handler, bool state)
	{
		var temp = handler;
		temp?.Invoke(this, new GenericSingleEventArgs<bool>(state));
	}

	private void Notify(EventHandler<GenericSingleEventArgs<string>>? handler, string value)
	{
		var temp = handler;
		temp?.Invoke(this, new GenericSingleEventArgs<string>(value));
	}

	private void HandleUserBoolSig(object sig)
	{
		if (sig is not BooleanSigData tempSig)
		{
			return;
		}

		if (_userBoolSigHandlers.TryGetValue(tempSig.Number, out var action))
		{
			action.Invoke(tempSig.OutputSig.BoolValue);
		}
	}

	private void HandleUserUshortSig(object sig)
	{
		if (sig is not UShortSigData tempSig) return;
		if (tempSig.Number != (ushort)FusionUshortJoins.AudioLevel) return;

		var temp = ProgramAudioChangeRequested;
		temp?.Invoke(this, new GenericSingleEventArgs<uint>(tempSig.OutputSig.UShortValue));
	}

	private void SystemStateOnReceived(object sig)
	{
		if (sig is not BooleanSigDataFixedName powerSig) return;

		var buttonState = powerSig.OutputSig.BoolValue;
		if (!buttonState) return;

		Logger.Debug(
			LogServiceTypes.Presentation,
			LogDeviceTypes.UserInterface,
			nameof(FusionInterface),
			"SystemStateOnReceived()");
		Notify(SystemStateChangeRequested, true);
	}

	private void SystemStateOffReceived(object sig)
	{
		if (!(sig is BooleanSigDataFixedName powerSig))
		{
			return;
		}

		bool buttonState = powerSig.OutputSig.BoolValue;
		if (buttonState)
		{
			Logger.Debug(
				LogServiceTypes.Presentation,
				LogDeviceTypes.UserInterface,
				nameof(FusionInterface),
				"SystemStateOffReceived()");
			Notify(SystemStateChangeRequested, false);
		}
	}

	private void DisplayPowerOnReceived(object sig)
	{
		if (sig is not BooleanSigDataFixedName powerSig)
		{
			return;
		}

		bool buttonState = powerSig.OutputSig.BoolValue;
		if (buttonState)
		{
			Logger.Debug(
				LogServiceTypes.Presentation,
				LogDeviceTypes.UserInterface,
				nameof(FusionInterface),
				"DisplayPowerOnReceived()");
			Notify(DisplayPowerChangeRequested, true);
		}
	}

	private void DisplayPowerOffReceived(object sig)
	{
		if (sig is not BooleanSigDataFixedName powerSig) return;
		bool buttonState = powerSig.OutputSig.BoolValue;
		if (!buttonState) return;

		Logger.Debug(
			LogServiceTypes.Presentation,
			LogDeviceTypes.UserInterface,
			nameof(FusionInterface),
			"DisplayPowerOffReceived()");
		Notify(DisplayPowerChangeRequested, false);
	}

	private void VideoBlankHandler(bool buttonState)
	{
		if (buttonState)
		{
			Notify(DisplayBlankChangeRequested);
		}
	}

	private void VideoFreezeHandler(bool buttonState)
	{
		if (buttonState)
		{
			Notify(DisplayFreezeChangeRequested);
		}
	}

	private void PcSelectHandler(bool buttonState)
	{
		if (!buttonState) return;
		var found = _sources.FirstOrDefault(x => x.Tags.Contains(PcTag));
		if (found == null) return;
		Notify(SourceSelectRequested, found.Id);
	}

	private void VgaSelectHandler(bool buttonState)
	{
		if (!buttonState) return;
		var found = _sources.FirstOrDefault(x => x.Tags.Contains(VgaTag));
		if (found != null)
		{
			Notify(SourceSelectRequested, found.Id);
		}
	}

	private void HdmiSelectHandler(bool buttonState)
	{
		if (!buttonState) return;
		var found = _sources.FirstOrDefault(x => x.Tags.Contains(HdmiTag));
		if (found != null)
		{
			Notify(SourceSelectRequested, found.Id);
		}
	}

	private void ToggleProgramMuteHandler(bool buttonState)
	{
		if (!buttonState) return;
		Notify(AudioMuteChangeRequested);
	}

	private void TogglePodiumMuteHandler(bool buttonState)
	{
		if (!buttonState) return;
		var found = _mics.FirstOrDefault(x => x.Tags.Contains(PodiumTag));
		if (found != null)
		{
			Notify(MicMuteChangeRequested, found.Id);
		}
	}

	private void ToggleMicMuteHandler(bool buttonState)
	{
		if (!buttonState) return;
		var found = _mics.FirstOrDefault(x => x.Tags.Contains(OtherMicTag));
		if (found != null)
		{
			Notify(MicMuteChangeRequested, found.Id);
		}
	}
}
