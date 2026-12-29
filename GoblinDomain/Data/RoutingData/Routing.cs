namespace GoblinDomain.Data.RoutingData;

/// <summary>Top-level AV routing configuration including sources, destinations, and matrix switchers.</summary>
public record Routing : BaseData
{
	/// <summary>Gets or sets a value indicating whether a route is made automatically when a source is selected.</summary>
	public bool RouteOnSourceSelect { get; init; }

	/// <summary>Gets or sets the ID of the source to route at system startup.</summary>
	public string StartupSource { get; init; } = string.Empty;

	/// <summary>Gets or sets the collection of AV sources available in this routing configuration.</summary>
	public List<Source> Sources { get; init; } = [];

	/// <summary>Gets or sets the collection of AV destinations in this routing configuration.</summary>
	public List<Destination> Destinations { get; init; } = [];

	/// <summary>Gets or sets the matrix switcher devices used to perform routing.</summary>
	public List<MatrixData> MatrixData { get; init; } = [];

	/// <summary>Gets or sets the graph edges that describe valid routing paths between nodes.</summary>
	public List<MatrixEdge> MatrixEdges { get; init; } = [];
}
