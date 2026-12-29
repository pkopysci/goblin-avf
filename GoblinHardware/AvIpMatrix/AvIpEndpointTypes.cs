namespace GoblinHardware.AvIpMatrix;

/// <summary>
/// Defines whether an AV-over-IP endpoint acts as a source or a destination.
/// </summary>
public enum AvIpEndpointTypes
{
	/// <summary>The endpoint type has not been assigned.</summary>
	NotSet,
	/// <summary>The endpoint encodes and transmits video over IP (transmitter/source).</summary>
	Encoder,
	/// <summary>The endpoint receives and decodes video from IP (receiver/destination).</summary>
	Decoder
}
