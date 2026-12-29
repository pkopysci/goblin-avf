namespace GoblinDomain.Data.TransportDeviceData;

/// <summary>A saved channel favorite entry for a transport device such as a cable box.</summary>
public record TransportFavorite : BaseData
{
	/// <summary>Gets or sets the display label shown for this favorite.</summary>
	public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the channel number or identifier to tune to.</summary>
	public string Number { get; init; } = string.Empty;
}
