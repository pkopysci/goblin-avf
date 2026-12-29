namespace GoblinDomain.Data.ConnectionData;

/// <summary>
/// Login information used to connect to a device for TCP/IP control.
/// </summary>
/// 
public record Authentication : BaseData
{
	/// <summary>
	/// Gets or sets the username used to log into the target device for control.
	/// </summary>
	public string UserName { get; init; } = string.Empty;

	/// <summary>
	/// Gets or sets the password used to log into the target device for control.
	/// </summary>
	public string Password { get; init; } = string.Empty;
}
