namespace GoblinDomain.Data.DspData;

/// <summary>A DSP logic trigger that fires when a named signal changes state.</summary>
public record LogicTrigger : BaseData
{
	/// <summary>Gets or sets the display label for this trigger.</summary>
    public string Label { get; init; } = string.Empty;

	/// <summary>Gets or sets the DSP signal tag name that activates this trigger.</summary>
    public string TagName { get; init; } = string.Empty;

	/// <summary>Gets or sets tags that define special behavior for this trigger.</summary>
    public List<string> Tags { get; init; } = [];
}
