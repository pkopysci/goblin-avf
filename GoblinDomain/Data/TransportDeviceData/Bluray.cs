using GoblinDomain.Data.ConnectionData;
using GoblinDomain.Data.DriverData;

namespace GoblinDomain.Data.TransportDeviceData;

/// <summary>Configuration data for a Blu-ray player device.</summary>
public record Bluray : BaseData
{
	/// <summary>Gets or sets the display label for the Blu-ray player.</summary>
	public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the connection settings used to control the Blu-ray player.</summary>
	public Connection Connection { get; init; } = new();

	/// <summary>Gets or sets driver-specific configuration attributes for the Blu-ray player.</summary>
	public List<UserAttribute> UserAttributes { get; init; } = [];
}
