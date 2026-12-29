namespace GoblinDomain.Data.DisplayData;

/// <summary>Custom IR or serial command strings for non-standard display freeze control.</summary>
public record CustomCommands
{
	/// <summary>Gets or sets the command string sent to enable video freeze on the display.</summary>
	public string FreezeOnTx { get; init; } = string.Empty;

	/// <summary>Gets or sets the expected response string when the display confirms freeze is active.</summary>
	public string FreezeOnRx { get; init; } = string.Empty;

	/// <summary>Gets or sets the command string sent to disable video freeze on the display.</summary>
	public string FreezeOffTx { get; init; } = string.Empty;

	/// <summary>Gets or sets the expected response string when the display confirms freeze is inactive.</summary>
	public string FreezeOffRx { get; init; } = string.Empty;
}
