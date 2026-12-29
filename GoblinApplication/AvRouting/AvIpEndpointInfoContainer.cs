using GoblinApplication.Base;

namespace GoblinApplication.AvRouting;

/// <summary>
/// Data object representing a single AV-over-IP endpoint
/// </summary>
public class AvIpEndpointInfoContainer : InfoContainer
{
    /// <summary>
    /// Default/empty Av over IP endpoint. Used when an endpoint query does not find a match.
    /// </summary>
    public static readonly AvIpEndpointInfoContainer EmptyAvIpEndpoint = new("EMPTYINFO", "EMPTY INFO", "alert", []);
    
    /// <summary>
    /// Instantiates a new instance of <see cref="AvIpEndpointInfoContainer"/>
    /// </summary>
    /// <param name="id">The unique ID of the device. Used for internal referencing.</param>
    /// <param name="label">The user-friendly name of the device.</param>
    /// <param name="icon">The image tag used for referencing the UI icon.</param>
    /// <param name="tags">A collection of custom tags used by the subscribed service.</param>
    /// <param name="isOnline">true = the device is currently connected for communication, false = device offline (defaults to false)</param>
    public AvIpEndpointInfoContainer(string id, string label, string icon, List<string> tags, bool isOnline = false)
        : base(id, label, icon, tags, isOnline)
    {
    }

    /// <summary>
    /// The unique id of the Av-over-IP AVR that controls the endpoint.
    /// </summary>
    public string HostAvrId { get; init; } = string.Empty;
    
    /// <summary>
    /// True = this endpoint is a decoder, false = this endpoint is an encoder.
    /// </summary>
    public bool IsDecoder { get; init; }
}