namespace GoblinDomain.Data.ConnectionData;

/// <summary>RS-232 serial communication specification for a device connection.</summary>
public record ComSpec
{
	/// <summary>Gets or sets the serial communication protocol (e.g., RS232).</summary>
	public string Protocol { get; init; } = string.Empty;

	/// <summary>Gets or sets the baud rate for serial communication.</summary>
	public int BaudRate { get; init; }

	/// <summary>Gets or sets the number of data bits per serial frame.</summary>
	public int DataBits { get; init; }

	/// <summary>Gets or sets the number of stop bits per serial frame.</summary>
	public int StopBits { get; init; }

	/// <summary>Gets or sets the hardware handshaking mode (e.g., None, RTS/CTS).</summary>
	public string HwHandshake { get; init; } = string.Empty;

	/// <summary>Gets or sets the software handshaking mode (e.g., None, XON/XOFF).</summary>
	public string SwHandshake { get; init; } = string.Empty;

	/// <summary>Gets or sets the parity bit setting (e.g., None, Even, Odd).</summary>
	public string Parity { get; init; } = string.Empty;
}
