using goblin_tools.GenericEventArgs;

namespace GoblinHardware.DisplayDevices;

/// <summary>
/// Common properties and methods for device that supports video freeze features.
/// </summary>
public interface IVideoFreezeDevice
{
	/// <summary>
	/// Event triggered whenever a video freeze status is reported by the display (if supported).
	/// </summary>
	event EventHandler<GenericSingleEventArgs<string>> VideoFreezeChanged;

	/// <summary>
	/// Gets a value indicating whether the video freeze is on or off.
	/// true = video frozen, false = in motion. Will be false if freeze is not supported.
	/// </summary>
	bool FreezeState { get; }

	/// <summary>
	/// If supported, will send the "freeze video on" command to the display hardware.
	/// Does nothing if video freeze is not supported.
	/// </summary>
	void FreezeOn();

	/// <summary>
	/// If supported, will send the "freeze video off" command to the display hardware.
	/// Does nothing if video freeze is not supported.
	/// </summary>
	void FreezeOff();
}
