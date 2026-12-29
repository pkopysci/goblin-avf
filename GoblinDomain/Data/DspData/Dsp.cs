using GoblinDomain.Data.ConnectionData;

namespace GoblinDomain.Data.DspData;

/// <summary>Configuration data for a DSP (digital signal processor) device.</summary>
public record Dsp : BaseData
{
	/// <summary>Gets or sets the DSP core slot number on the Crestron control system.</summary>
	public int CoreId { get; init; }

	/// <summary>Gets or sets the IDs of other devices this DSP depends on before initializing.</summary>
	public List<string> Dependencies { get; init; } = [];

	/// <summary>Gets or sets the connection settings used to control the DSP.</summary>
	public Connection Connection { get; init; } = new();

	/// <summary>Gets or sets the DSP program presets available for recall.</summary>
	public List<Preset> Presets { get; init; } = [];

	/// <summary>Gets or sets the logic triggers associated with this DSP.</summary>
	public List<LogicTrigger> LogicTriggers { get; init; } = [];
}
