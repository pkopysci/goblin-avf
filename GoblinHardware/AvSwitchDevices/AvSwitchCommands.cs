namespace GoblinHardware.AvSwitchDevices;

/// <summary>
/// Command types used by various AV switchers for device control.
/// </summary>
public enum AvSwitchCommands
{
	/// <summary>Route a video signal from an input to an output.</summary>
	RouteVideo,
	/// <summary>Route an audio signal from an input to an output.</summary>
	RouteAudio,
	/// <summary>Query the current video route on an output.</summary>
	VideoRouteQuery,
	/// <summary>Query the current audio route on an output.</summary>
	AudioRouteQuery,
	/// <summary>Enable video blanking (mute the video output).</summary>
	VideoBlankOn,
	/// <summary>Disable video blanking (restore the video output).</summary>
	VideoBlankOff,
	/// <summary>Toggle the current video blank state.</summary>
	VideoBlankToggle,
	/// <summary>Query the current video blank state.</summary>
	VideoBlankQuery,
	/// <summary>Enable video freeze (hold the last frame).</summary>
	VideoFreezeOn,
	/// <summary>Disable video freeze (resume live video).</summary>
	VideoFreezeOff,
	/// <summary>Toggle the current video freeze state.</summary>
	VideoFreezeToggle,
	/// <summary>Query the current video freeze state.</summary>
	VideoFreezeQuery,
	/// <summary>Mute the audio output.</summary>
	AudioMuteOn,
	/// <summary>Unmute the audio output.</summary>
	AudioMuteOff,
	/// <summary>Toggle the current audio mute state.</summary>
	AudioMuteToggle,
	/// <summary>Query the current audio mute state.</summary>
	AudioMuteQuery,
	/// <summary>Set the audio output volume to a specific level.</summary>
	VolumeSet,
	/// <summary>Query the current audio volume level.</summary>
	VolumeQuery,
	/// <summary>Send a handshake command to establish or verify communication.</summary>
	Handshake,
}
