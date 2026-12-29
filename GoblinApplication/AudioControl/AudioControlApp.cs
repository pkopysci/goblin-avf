using System.Collections.ObjectModel;
using GoblinApplication.Base;
using goblin_tools.GenericEventArgs;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinHardware.AudioDevices;
using GoblinHardware.BaseDevice;
using GoblinHardware.Redundancy;
using GoblinHardware.Routable;

namespace GoblinApplication.AudioControl;

/// <summary>
/// Class for handling audio adjustments and updates.
/// </summary>
internal class AudioControlApp : IAudioControlApp, IAudioPresetApp, IAudioRedundancyApp, IDisposable
{
private readonly DeviceContainer<IAudioControl> _dspDevices;
private readonly List<AudioChannelInfoContainer> _inputChannels;
private readonly List<AudioChannelInfoContainer> _outputChannels;
private readonly Dictionary<string, List<InfoContainer>> _allPresets;
private bool _disposed;

/// <summary>
/// Initializes a new instance of the <see cref="AudioControlApp"/> class.
/// </summary>
/// <param name="dspDevices">Collection of all devices in the system with audio controls.</param>
/// <param name="inputChannels">Collection of all input audio channels in the system with level control.</param>
/// <param name="outputChannels">Collection of all audio output channels in the system with level control.</param>
/// <param name="allPresets">Collection of audio preset data that was included in the config.</param>
public AudioControlApp(
	DeviceContainer<IAudioControl> dspDevices,
	List<AudioChannelInfoContainer> inputChannels,
	List<AudioChannelInfoContainer> outputChannels,
	Dictionary<string, List<InfoContainer>> allPresets)
{
	_dspDevices = dspDevices;
	_inputChannels = inputChannels;
	_outputChannels = outputChannels;
	_allPresets = allPresets;
	SubscribeDevices();
}

~AudioControlApp()
{
	Dispose(false);
}

/// <inheritdoc/>
public event EventHandler<GenericSingleEventArgs<string>>? AudioOutputLevelChanged;

/// <inheritdoc/>
public event EventHandler<GenericSingleEventArgs<string>>? AudioOutputMuteChanged;

/// <inheritdoc/>
public event EventHandler<GenericSingleEventArgs<string>>? AudioInputLevelChanged;

/// <inheritdoc/>
public event EventHandler<GenericSingleEventArgs<string>>? AudioInputMuteChanged;

/// <inheritdoc/>
public event EventHandler<GenericSingleEventArgs<string>>? AudioDspConnectionStatusChanged;

/// <inheritdoc/>
public event EventHandler<GenericSingleEventArgs<string>>? AudioOutputRouteChanged;

/// <inheritdoc/>
public event EventHandler<GenericDualEventArgs<string, string>>? AudioZoneEnableChanged;

/// <inheritdoc/>
public event EventHandler<GenericSingleEventArgs<string>>? AudioDeviceRedundancyChanged;

/// <inheritdoc/>
public event EventHandler<GenericSingleEventArgs<string>>? AudioDeviceBackupConnectionChanged;

/// <inheritdoc/>
public ReadOnlyCollection<AudioChannelInfoContainer> GetAudioInputChannels()
{
	return new ReadOnlyCollection<AudioChannelInfoContainer>(_inputChannels);
}

/// <inheritdoc/>
public ReadOnlyCollection<AudioChannelInfoContainer> GetAudioOutputChannels()
{
	return new ReadOnlyCollection<AudioChannelInfoContainer>(_outputChannels);
}

/// <inheritdoc/>
public ReadOnlyCollection<DspInfoContainer> GetAllAudioDspDevices()
{
	var deviceInfo = new List<DspInfoContainer>();
	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		_allPresets.TryGetValue(dsp.Id, out var presets);
		deviceInfo.Add(new DspInfoContainer(dsp.Id, dsp.Label, string.Empty, [], dsp.IsOnline)
		{
			Manufacturer = dsp.Manufacturer,
			Model = dsp.Model,
			Presets = presets ?? []
		});
	}

	return new ReadOnlyCollection<DspInfoContainer>(deviceInfo);
}

/// <inheritdoc/>
public bool QueryAudioDspConnectionStatus(string id)
{
	var device = _dspDevices.GetDevice(id);
	if (device == null)
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			$"QueryAudioDspConnectionStatus() - No device with id {id}");
		return false;
	}
	
	return device.IsOnline;
}

/// <inheritdoc/>
public int QueryAudioInputLevel(string id)
{
	if (string.IsNullOrEmpty(id))
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			"QueryAudioInputLevel() - id cannot be null or empty.");
		return 0;
	}

	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (dsp.GetAudioInputIds().Contains(id))
		{
			return dsp.GetAudioInputLevel(id);
		}
	}

	Logger.Warn(
		LogServiceTypes.Application,
		LogDeviceTypes.Dsp,
		nameof(AudioControlApp),
		$"QueryAudioInputLevel() - Could not find channel with ID {id}.");
	return 0;
}

/// <inheritdoc/>
public int QueryAudioOutputLevel(string id)
{
	if (string.IsNullOrEmpty(id))
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			"QueryAudioOutputLevel() - id cannot be null or empty.");
		return 0;
	}

	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (dsp.GetAudioOutputIds().Contains(id))
		{
			return dsp.GetAudioOutputLevel(id);
		}
	}

	Logger.Warn(
		LogServiceTypes.Application,
		LogDeviceTypes.Dsp,
		nameof(AudioControlApp),
		$"QueryAudioOutputLevel() - Could not find channel with ID {id}.");
	return 0;
}

/// <inheritdoc/>
public bool QueryAudioOutputMute(string id)
{
	if (string.IsNullOrEmpty(id))
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			"QueryAudioOutputMute() - id cannot be null or empty.");
		return false;
	}
	
	Logger.Debug(
		LogServiceTypes.Application,
		LogDeviceTypes.Dsp,
		nameof(AudioControlApp),
		$"QueryAudioOutputMute({id})");
	
	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (dsp.GetAudioOutputIds().Contains(id))
		{
			return dsp.GetAudioOutputMute(id);
		}
	}
	Logger.Warn(
		LogServiceTypes.Application,
		LogDeviceTypes.Dsp,
		nameof(AudioControlApp),
		$"QueryAudioOutputMute() - Could not find channel with ID {id}.");
	return false;
}

/// <inheritdoc/>
public string QueryAudioOutputRoute(string id)
{
	if (string.IsNullOrEmpty(id))
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			"QueryAudioOutputRoute() - id cannot be null or empty.");
			
		return string.Empty;
	}

	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (dsp.GetAudioOutputIds().Contains(id) && dsp is IAudioRoutable routable)
		{
			return routable.GetCurrentAudioSource(id);
		}
	}
	
	return string.Empty;
}

/// <inheritdoc/>
public bool QueryAudioInputMute(string id)
{
	if (string.IsNullOrEmpty(id))
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			"QueryAudioInputMute() - id cannot be null or empty.");
		return false;
	}

	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (dsp.GetAudioInputIds().Contains(id))
		{
			return dsp.GetAudioInputMute(id);
		}
	}
	
	Logger.Warn(
		LogServiceTypes.Application,
		LogDeviceTypes.Dsp,
		nameof(AudioControlApp),
		$"QueryAudioInputMute() - Could not find channel with ID {id}.");
	
	return false;
}

/// <inheritdoc/>
public bool QueryAudioZoneState(string channelId, string zoneId)
{
	if (string.IsNullOrEmpty(channelId) || string.IsNullOrEmpty(zoneId))
	{

		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			$"QueryAudioZoneState({channelId}, {zoneId}) - No argument can be null or empty.");

		return false;
	}

	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (dsp is not IAudioZoneEnabler) continue;
		if ((dsp.GetAudioInputIds().Contains(channelId) || dsp.GetAudioOutputIds().Contains(channelId))
			&& dsp is IAudioZoneEnabler zoneEnabler)
		{
			return zoneEnabler.QueryAudioZoneEnable(channelId, zoneId);
		}
	}
	
	Logger.Error(
		LogServiceTypes.Application,
		LogDeviceTypes.Dsp,
		nameof(AudioControlApp),
		$"QueryAudioZoneState() - Could not find channel with ID {channelId}.");
	
	return false;
}

/// <inheritdoc/>
public void SetAudioInputLevel(string id, int level)
{
	ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));
	if (level is < 0 or > 100)
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			$"SetAudioInputLevel() - level {level} is out of range 0-100.");
		
		return;
	}
	
	Logger.Debug(
		LogServiceTypes.Application,
		LogDeviceTypes.Dsp,
		nameof(AudioControlApp),
		$"SetAudioInputLevel({id}, {level})");

	var found = false;
	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (!dsp.GetAudioInputIds().Contains(id)) continue;
		dsp.SetAudioInputLevel(id, level);
		found = true;
		break;
	}

	if (!found)
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			$"SetAudioInputLevel() - Could not find input with ID {id}.");
	}
}

/// <inheritdoc/>
public void SetAudioInputMute(string id, bool mute)
{
	ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));

	bool found = false;
	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (dsp.GetAudioInputIds().Contains(id))
		{
			found = true;
			dsp.SetAudioInputMute(id, mute);
			break;
		}
	}

	if (!found)
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			$"SetAudioInputMute() - Could not find input with ID {id}.");
	}
}

/// <inheritdoc/>
public void SetAudioOutputLevel(string id, int level)
{
	ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));
	if (level is < 0 or > 100)
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			$"SetAudioOutputLevel() - level {level} is out of range 0-100.");
		return;
	}

	var found = false;
	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (dsp.GetAudioOutputIds().Contains(id))
		{
			dsp.SetAudioOutputLevel(id, level);
			found = true;
			break;
		}
	}

	if (!found)
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			$"SetAudioOutputLevel() - Could not find output with ID {id}.");
	}
}

/// <inheritdoc/>
public void SetAudioOutputMute(string id, bool mute)
{
	ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));
	
	Logger.Debug(
		LogServiceTypes.Application,
		LogDeviceTypes.Dsp,
		nameof(AudioControlApp),
		$"SetAudioOutputMute({id}, {mute})");
	
	var found = false;
	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (!dsp.GetAudioOutputIds().Contains(id)) continue;
		found = true;
		dsp.SetAudioOutputMute(id, mute);
		break;
	}

	if (!found)
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			$"SetAudioOutputMute() - Could not find output with ID {id}.");
	}
}

/// <inheritdoc/>
public void SetAudioOutputRoute(string srcId, string destId)
{
	if (string.IsNullOrEmpty(srcId) || string.IsNullOrEmpty(destId))
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			$"SetAudioOutputRoute({srcId}, {destId}) - arguments cannot be null or empty.");
		
		return;
	}
	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (!dsp.GetAudioOutputIds().Contains(destId) || dsp is not IAudioRoutable routable) continue;
		routable.RouteAudio(srcId, destId);
		break;
	}
}

/// <inheritdoc/>
public void ToggleAudioZoneState(string channelId, string zoneId)
{
	if (string.IsNullOrEmpty(channelId) || string.IsNullOrEmpty(zoneId))
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			$"ToggleAudioZoneState({channelId}, {zoneId}) - channelId and zoneId cannot be null.");
		return;
	}

	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (dsp is not IAudioZoneEnabler enabler) continue;
		if (dsp.GetAudioInputIds().Contains(channelId) || dsp.GetAudioOutputIds().Contains(channelId))
		{
			enabler.ToggleAudioZoneEnable(channelId, zoneId);
		}
	}
}

/// <inheritdoc/>
public void SetAudioZoneState(string channelId, string zoneId, bool state)
{
	if (string.IsNullOrEmpty(channelId) || string.IsNullOrEmpty(zoneId))
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			$"SetAudioZoneState({channelId}, {zoneId}, {state}) - channelId and zoneId cannot be null or empty.");
		
		return;
	}

	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		if (dsp is not IAudioZoneEnabler enabler) continue;
		if (dsp.GetAudioInputIds().Contains(channelId) || dsp.GetAudioOutputIds().Contains(channelId))
		{
			enabler.SetAudioZoneEnable(channelId, zoneId, state);
		}
	}
}

/// <inheritdoc/>
public ReadOnlyCollection<InfoContainer> QueryDspAudioPresets(string dspId)
{
	return _allPresets.TryGetValue(dspId, out var presets) ? 
		new ReadOnlyCollection<InfoContainer>(presets) :
		new ReadOnlyCollection<InfoContainer>([]);
}

/// <inheritdoc/>
public IReadOnlyCollection<RedundantDeviceInfoContainer> GetAllRedundantAudioDevices()
{
	List<RedundantDeviceInfoContainer> info = [];
	foreach (var device in _dspDevices.GetAllDevices())
	{
		if (device is not IRedundancySupport supportsRedundancy) continue;
		info.Add(new RedundantDeviceInfoContainer(device.Id, device.Label, string.Empty, [], device.IsOnline)
		{
			Manufacturer = device.Manufacturer,
			Model = device.Model,
			RedundantDeviceActive = supportsRedundancy.BackupDeviceActive,
			RedundantDeviceOnline = supportsRedundancy.BackupDeviceOnline,
			RedundantDeviceExists = supportsRedundancy.BackupDeviceExists,
		});
	}

	return info.AsReadOnly();
}

/// <inheritdoc/>
public RedundantDeviceInfoContainer? GetRedundantAudioDevice(string id)
{
	var device = _dspDevices.GetDevice(id);
	if (device is not IRedundancySupport supportsRedundancy) return null;

	return new RedundantDeviceInfoContainer(device.Id, device.Label, string.Empty, [], device.IsOnline)
	{
		Manufacturer = device.Manufacturer,
		Model = device.Model,
		RedundantDeviceActive = supportsRedundancy.BackupDeviceActive,
		RedundantDeviceOnline = supportsRedundancy.BackupDeviceOnline,
		RedundantDeviceExists = supportsRedundancy.BackupDeviceExists,
	};
}

/// <inheritdoc/>
public void RecallAudioPreset(string dspId, string presetId)
{
	var dsp = _dspDevices.GetDevice(dspId);
	if (dsp == null)
	{
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.Dsp,
			nameof(AudioControlApp),
			$"RecallAudioPreset({dspId}, {presetId}) - DSP not found.");
		
		return;
	}

	Logger.Debug(
		LogServiceTypes.Application,
		LogDeviceTypes.Dsp,
		nameof(AudioControlApp),
		$"RecallAudioPreset({dspId}, {presetId})");
	
	dsp.RecallAudioPreset(presetId);
}

public void Dispose()
{
	Dispose(true);
	GC.SuppressFinalize(this);
}

private void SubscribeDevices()
{
	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		dsp.ConnectionChanged += DspConnectionChangeHandler;
		dsp.AudioInputLevelChanged += AudioInputLevelChangeHandler;
		dsp.AudioInputMuteChanged += AudioInputMuteChangeHandler;
		dsp.AudioOutputLevelChanged += AudioOutputLevelChangeHandler;
		dsp.AudioOutputMuteChanged += AudioOutputMuteChangeHandler;

		if (dsp is IAudioRoutable routable)
		{
			routable.AudioRouteChanged += AudioRouteChangeHandler;
		}

		if (dsp is IAudioZoneEnabler dspZoneControllable)
		{
			dspZoneControllable.AudioZoneEnableChanged += ZoneEnableChangeHandler;
		}

		if (dsp is IRedundancySupport supportsBackup)
		{
			supportsBackup.BackupDeviceConnectionChanged += OnBackupDeviceConnectionChanged;
			supportsBackup.RedundancyStateChanged += OnRedundancyStateChanged;
		}
	}
}

private void UnsubscribeDevices()
{
	foreach (var dsp in _dspDevices.GetAllDevices())
	{
		dsp.ConnectionChanged -= DspConnectionChangeHandler;
		dsp.AudioInputLevelChanged -= AudioInputLevelChangeHandler;
		dsp.AudioInputMuteChanged -= AudioInputMuteChangeHandler;
		dsp.AudioOutputLevelChanged -= AudioOutputLevelChangeHandler;
		dsp.AudioOutputMuteChanged -= AudioOutputMuteChangeHandler;
		
		if (dsp is IAudioRoutable routable)
		{
			routable.AudioRouteChanged -= AudioRouteChangeHandler;
		}

		if (dsp is IAudioZoneEnabler dspZoneControllable)
		{
			dspZoneControllable.AudioZoneEnableChanged -= ZoneEnableChangeHandler;
		}

		if (dsp is IRedundancySupport supportsBackup)
		{
			supportsBackup.BackupDeviceConnectionChanged -= OnBackupDeviceConnectionChanged;
			supportsBackup.RedundancyStateChanged -= OnRedundancyStateChanged;
		}
	}
}

private void DspConnectionChangeHandler(object? sender, GenericSingleEventArgs<string> e)
{
	Notify(AudioDspConnectionStatusChanged, e.Arg);
}

private void OnRedundancyStateChanged(object? sender, GenericSingleEventArgs<string> e)
{
	var temp = AudioDeviceRedundancyChanged;
	temp?.Invoke(this, e);
}

private void OnBackupDeviceConnectionChanged(object? sender, GenericSingleEventArgs<string> e)
{
	var temp = AudioDeviceBackupConnectionChanged;
	temp?.Invoke(this, e);
}

private void ZoneEnableChangeHandler(object? sender, GenericDualEventArgs<string, string> e)
{
	var temp = AudioZoneEnableChanged;
	temp?.Invoke(this, e);
}

private void AudioOutputMuteChangeHandler(object? sender, GenericDualEventArgs<string, string> e)
{
	Notify(AudioOutputMuteChanged, e.Arg2);
}

private void AudioOutputLevelChangeHandler(object? sender, GenericDualEventArgs<string, string> e)
{
	Notify(AudioOutputLevelChanged, e.Arg2);
}

private void AudioInputMuteChangeHandler(object? sender, GenericDualEventArgs<string, string> e)
{
	Notify(AudioInputMuteChanged, e.Arg2);
}

private void AudioInputLevelChangeHandler(object? sender, GenericDualEventArgs<string, string> e)
{
	Notify(AudioInputLevelChanged, e.Arg2);
}

private void AudioRouteChangeHandler(object? sender, GenericDualEventArgs<string, string> e)
{
	Notify(AudioOutputRouteChanged, e.Arg2);
}

private void Dispose(bool disposing)
{
	if (_disposed) return;
	if (disposing)
	{
		UnsubscribeDevices();
	}

	_disposed = true;
}

private void Notify(EventHandler<GenericSingleEventArgs<string>>? handler, string arg)
{
	handler?.Invoke(this, new GenericSingleEventArgs<string>(arg));
}
}
