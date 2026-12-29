namespace GoblinDomain.Data.DriverData;

/// <summary>
/// Configuration item for a tcp or serial connection.
/// Valid values:
/// String, Number, Hex, Boolean.
/// </summary>
public record UserAttribute : BaseData
{
	/// <summary>Gets or sets the data type of this attribute (e.g., String, Number, Hex, Boolean).</summary>
	public string DataType { get; init; } = string.Empty;

	/// <summary>Gets or sets the value of this attribute.</summary>
	public string Value { get; init; } = string.Empty;
}
