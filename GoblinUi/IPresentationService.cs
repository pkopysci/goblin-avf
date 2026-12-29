namespace GoblinUi;

/// <summary>
/// Minimum features of any presentation service implementation.
/// </summary>
public interface IPresentationService
{
	/// <summary>
	/// Connect and register all interface connections.
	/// </summary>
	void Initialize();
}
