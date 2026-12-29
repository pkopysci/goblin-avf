namespace GoblinUi.Fusion;

internal class FusionDeviceData
{
	public string Id { get; init; } = string.Empty;
	public string Label { get; init; } = string.Empty;
	public string TypeTag { get; init; } = string.Empty;
	public DateTime StartTime { get; set; } = DateTime.MinValue;
	public string[] Tags { get; init; } = [];
}