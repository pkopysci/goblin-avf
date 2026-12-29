using GoblinDomain.Data.ConnectionData;
using GoblinDomain.Data.DriverData;

namespace GoblinDomain.Data.TransportDeviceData;

/// <summary>Configuration data for a cable box or TV tuner device.</summary>
public record CableBox : BaseData
{
	/// <summary>Gets or sets the display label for the cable box.</summary>
	public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the connection settings used to control the cable box.</summary>
	public Connection Connection { get; init; } = new();

	/// <summary>Gets or sets driver-specific configuration attributes for the cable box.</summary>
	public List<UserAttribute> UserAttributes { get; init; } = [];

	/// <summary>Gets or sets the saved channel favorites available on this cable box.</summary>
	public List<TransportFavorite> Favorites { get; init; } = [];
}
