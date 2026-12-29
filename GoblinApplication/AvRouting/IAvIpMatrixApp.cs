using System.Collections.ObjectModel;
using goblin_tools.GenericEventArgs;
using GoblinHardware.AvIpMatrix;

namespace GoblinApplication.AvRouting;

/// <summary>
/// Required interface for any application service that exposes details for any AVR that implements
/// <see cref="IAvIpMatrix"/>.
/// </summary>
public interface IAvIpMatrixApp
{

    /// <summary>
    /// Triggered when an endpoint online/offline status change is reported by an AV-over IP AVR device.
    /// </summary>
    event EventHandler<GenericDualEventArgs<string, string>>? AvIpEndpointConnectionChanged; 
    
    /// <summary>
    /// True = there is an AV over IP router in the configuration
    /// </summary>
    bool AvIpRouterExists { get; }

    /// <summary>
    /// Get all AV-over-IP endpoints in the system configuration.
    /// </summary>
    /// <returns>A collection of data objects representing all AV/IP endpoints in the system."</returns>
    ReadOnlyCollection<AvIpEndpointInfoContainer> GetAllAvIpEndpoints();

    /// <summary>
    /// Attempt to retrieve the endpoint info container for the given AV-over-IP endpoint ID. 
    /// </summary>
    /// <param name="id">The unique ID of the endpoint to retrieve.</param>
    /// <param name="deviceInfo">The reference to store the device if found.</param>
    /// <returns>True if there are AvIpEndpoints in the system and a match was found. False otherwise.</returns>
    bool TryGetAvIpEndpointInfoContainer(string id, out AvIpEndpointInfoContainer deviceInfo);
}