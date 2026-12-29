namespace GoblinHardware.AvIpMatrix;

/// <summary>
/// required methods and properties for implementing a transmitter or receiver AV-IP endpoint.
/// </summary>
public interface IAvIpEndpoint
{
	/// <summary>
	/// The unique id of this device.
	/// </summary>
	string Id { get; }
	
	/// <summary>
	/// The user-friendly name of the device.
	/// </summary>
	string Label { get; }
	
	/// <summary>
	/// The company that makes the device.
	/// </summary>
	public string Manufacturer { get; }
	
	/// <summary>
	/// The model name of the device.
	/// </summary>
	public string Model { get; }
	
	/// <summary>
	/// Gets a value indicating whether the Av over IP endpoint is online or offline (true or false).
	/// </summary>
	bool IsOnline { get; }

	/// <summary>
	/// Gets what type of endpoint the device is (encoder or decoder).
	/// </summary>
	AvIpEndpointTypes EndpointType { get; }
}
