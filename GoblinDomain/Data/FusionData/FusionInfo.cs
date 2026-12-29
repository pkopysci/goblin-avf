namespace GoblinDomain.Data.FusionData;

/// <summary>Configuration data for integrating the room with Crestron Fusion.</summary>
public record FusionInfo : BaseData
{
	/// <summary>Gets or sets the room name as it appears in the Fusion server.</summary>
	public string RoomName { get; init; } = string.Empty;

	/// <summary>Gets or sets the globally unique identifier assigned to this room in Fusion.</summary>
	public string GUID { get; init; } = string.Empty;

	/// <summary>Gets or sets the IP-ID used for the Fusion symbol on the control system.</summary>
	public int IpId { get; init; }
}
