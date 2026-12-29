using GoblinDomain.Data.ConnectionData;

namespace GoblinDomain.Data.RoutingData;

/// <summary>Configuration data for an AV matrix switcher device.</summary>
public record MatrixData : BaseData
{
	/// <summary>Gets or sets the display label for this matrix switcher.</summary>
	public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the driver class name used to control this matrix switcher.</summary>
	public string ClassName { get; init; } = string.Empty;

	/// <summary>Gets or sets the total number of inputs on this matrix switcher.</summary>
	public int Inputs { get; init; }

	/// <summary>Gets or sets the total number of outputs on this matrix switcher.</summary>
	public int Outputs { get; init; }

	/// <summary>Gets or sets the connection settings used to control this matrix switcher.</summary>
	public Connection Connection { get; init; } = new();
}
