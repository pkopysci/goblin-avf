namespace GoblinDomain.Data.ConnectionData;

/// <summary>
/// Configuration data object for TCP/IP, RS-232, or IR control of a device.
/// </summary>
public record Connection : BaseData
{
	/// <summary>
	/// Gets or sets the communication method (tcp, ir, or serial).
	/// </summary>
	public string Transport { get; init; } = string.Empty;

	/// <summary>
	/// Gets or sets the DLL that should be loaded when using Crestron Certified Drivers.
	/// </summary>
	public string Driver { get; init; } = string.Empty;

	/// <summary>
	/// Gets or sets the IP address or hostname used to control the device.
	/// if Transport is serial or IR, then this should contain either 'control' for the root control system,
	/// or the ID of the endpoint the device is connected to.
	/// </summary>
	public string Host { get; init; } = string.Empty;

	/// <summary>
	/// The hostname or IP address of a redundant device. This can be left at the default value (string.Empty) if
	/// there is no redundancy in the system.
	/// </summary>
	public string BackupHost { get; init; } = string.Empty;

	/// <summary>
	/// Format is "00.00.00.00.00.00"
	/// </summary>
	public string MacAddress { get; init; } = string.Empty;

	/// <summary>
	/// Gets or sets the TCP/IP, rs-232, or ir port used to control the device.
	/// </summary>
	public int Port { get; init; } = 0;

	/// <summary>
	/// The port used to connect to a redundant/backup device. This can be omitted if there is no backup in the
	/// system design.
	/// </summary>
	public int BackupPort { get; init; } = 0;

	/// <summary>
	/// Gets or sets the credentials used to log into the device.
	/// </summary>
	public Authentication Authentication { get; init; } = new();

	/// <summary>
	/// Gets or sets the serial communication protocol if the device is serial controlled.
	/// </summary>
	public ComSpec ComSpec { get; init; } = new();
}
