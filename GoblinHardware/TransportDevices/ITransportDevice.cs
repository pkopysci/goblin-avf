using GoblinHardware.BaseDevice;

namespace GoblinHardware.TransportDevices;

/// <summary>
/// Interface to be implemented by any class that uses transport commands (Blu-ray, DVD player, etc.).
/// </summary>
public interface ITransportDevice : IBaseDevice
{
	/// <summary>Gets a value indicating whether this device supports color-coded transport buttons.</summary>
	bool SupportsColorButtons { get; }
	/// <summary>Gets a value indicating whether this device supports discrete power on and off commands.</summary>
	bool SupportsDiscretePower { get; }
	/// <summary>Configure the device with its unique identifier and display label.</summary>
	/// <param name="id">The unique identifier for this device.</param>
	/// <param name="label">The user-friendly display name for this device.</param>
	void Initialize(string id, string label);
	/// <summary>Send the power on command to the device.</summary>
	void PowerOn();
	/// <summary>Send the power off command to the device.</summary>
	void PowerOff();
	/// <summary>Toggle the device power state.</summary>
	void PowerToggle();
	/// <summary>Open the on-screen program guide.</summary>
	void Guide();
	/// <summary>Display device or program information.</summary>
	void Info();
	/// <summary>Send the exit command to dismiss a menu or overlay.</summary>
	void Exit();
	/// <summary>Navigate back to the previous screen.</summary>
	void Back();
	/// <summary>Move the cursor or selection up.</summary>
	void NavUp();
	/// <summary>Move the cursor or selection down.</summary>
	void NavDown();
	/// <summary>Move the cursor or selection left.</summary>
	void NavLeft();
	/// <summary>Move the cursor or selection right.</summary>
	void NavRight();
	/// <summary>Confirm or select the currently highlighted item.</summary>
	void Select();
}
