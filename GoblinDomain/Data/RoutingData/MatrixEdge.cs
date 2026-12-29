namespace GoblinDomain.Data.RoutingData;

/// <summary>A directed edge in the AV routing graph connecting a source node to a destination node.</summary>
public record MatrixEdge : BaseData
{
	/// <summary>Gets or sets the ID of the source routing node at the start of this edge.</summary>
	public string StartNodeId { get; init; } = string.Empty;

	/// <summary>Gets or sets the ID of the destination routing node at the end of this edge.</summary>
	public string EndNodeId { get; init; } = string.Empty;
}
