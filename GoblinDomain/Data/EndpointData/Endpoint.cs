namespace GoblinDomain.Data.EndpointData;

/// <summary>Configuration data for a remote AV endpoint device such as a wall plate or DM receiver.</summary>
public record Endpoint : BaseData
{
	/// <summary>Gets or sets the network port used to communicate with the endpoint.</summary>
	public int Port { get; init; }

	/// <summary>Gets or sets the IP address or hostname of the endpoint.</summary>
	public string Host { get; init; } = string.Empty;

	/// <summary>Gets or sets the driver library file that controls the endpoint.</summary>
	public string Library { get; init; } = string.Empty;

	/// <summary>Gets or sets the driver class name within the library used to control the endpoint.</summary>
	public string Class { get; init; } = string.Empty;

	/// <summary>Gets or sets the relay port numbers available on this endpoint.</summary>
	public int[] Relays { get; init; } = [];

	/// <summary>Gets or sets the COM port numbers available on this endpoint.</summary>
	public int[] Comports { get; init; } = [];

	/// <summary>Gets or sets the IR port numbers available on this endpoint.</summary>
	public int[] IrPorts { get; init; } = [];
}
