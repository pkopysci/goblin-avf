using GoblinDomain.Data.EndpointData;
using GoblinHardware.BaseDevice;

namespace GoblinHardware.EndpointDevices;

/// <summary>
/// Common properties and methods for all endpoint devices (such as DM-TX and RMC-100s).
/// </summary>
public interface IEndpointDevice : IBaseDevice
{
	/// <summary>
	/// Gets a value indicating whether the object has been registered.
	/// </summary>
	bool IsRegistered { get; }

	/// <summary>
	/// Gets a value indicating whether the endpoint supports relay controls.
	/// </summary>
	bool SupportsRelays { get; }

	/// <summary>
	/// Gets a value indicating whether the endpoint supports RS-232 controls.
	/// </summary>
	bool SupportsRs232 { get; }

	/// <summary>
	/// Initialize the internal control objects based on the given config information.
	/// </summary>
	/// <param name="configData">data object containing connection and port information.</param>
	void Initialize(Endpoint configData);
	
	/// <summary>
	/// Register any connections or control interfaces on the underlying hardware control.
	/// </summary>
	void Register();
}
