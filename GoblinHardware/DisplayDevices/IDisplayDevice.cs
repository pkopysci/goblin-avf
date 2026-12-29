using GoblinHardware.BaseDevice;
using GoblinHardware.PowerControl;

namespace GoblinHardware.DisplayDevices;

/// <summary>
/// Common attributes and methods of all video display devices.
/// </summary>
public interface IDisplayDevice : IBaseDevice, IPowerControllable
{

	/// <summary>
	/// Gets or sets a value that indicates whether the object should
	/// try to reconnect if disconnected from the hardware for any reason.
	/// </summary>
	bool EnableReconnect { get; set; }

	/// <summary>
	/// Allow the display device to poll for current status based on a device-specific interval.
	/// </summary>
	void EnablePolling();

	/// <summary>
	/// Disable the polling functions if they are enabled.
	/// </summary>
	void DisablePolling();

	/// <summary>
	/// Configure the underlying connection of the display.
	/// </summary>
	/// <param name="ipAddress">The IP address or hostname to connect to.</param>
	/// <param name="port">The port number used to connect to the device.</param>
	/// <param name="label">The user-friendly name of the display.</param>
	/// <param name="id">The unique ID of the display used when referencing it for control.</param>
	void Initialize(string ipAddress, int port, string label, string id);
}
