using System.Collections.ObjectModel;
using GoblinApplication.Base;
using goblin_tools.GenericEventArgs;
using GoblinDomain.Data.EndpointData;
using GoblinHardware.BaseDevice;
using GoblinHardware.EndpointDevices;

namespace GoblinApplication.EndpointControl;

/// <summary>
/// Endpoint device control application.
/// </summary>
internal sealed class EndpointControlApp : BaseApp<IEndpointDevice, Endpoint>, IEndpointControlApp
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EndpointControlApp"/> class.
    /// </summary>
    /// <param name="devices">System collection of endpoint control objects.</param>
    /// <param name="data">Configuration data for all endpoints in the system.</param>
    public EndpointControlApp(DeviceContainer<IEndpointDevice> devices, ReadOnlyCollection<Endpoint> data)
        : base(devices, data)
    {
        RegisterHandlers();
    }

    /// <inheritdoc/>
    public event EventHandler<GenericDualEventArgs<string, int>>? EndpointRelayChanged;

    /// <inheritdoc/>
    public event EventHandler<GenericDualEventArgs<string, bool>>? EndpointConnectionChanged;

    /// <inheritdoc/>
    public void LatchRelayClosed(string id, int index)
    {
        var found = GetDevice(id);
        if (found is IRelayDevice relayDev)
        {
            relayDev.LatchRelayClosed(index);
        }
    }

    /// <inheritdoc/>
    public void LatchRelayOpen(string id, int index)
    {
        var found = GetDevice(id);
        if (found is IRelayDevice relayDev)
        {
            relayDev.LatchRelayOpen(index);
        }
    }

    /// <inheritdoc/>
    public void PulseEndpointRelay(string id, int index, int timeMs)
    {
        var found = GetDevice(id);
        if (found is IRelayDevice relayDev)
        {
            relayDev.PulseRelay(index, timeMs);
        }
    }

    /// <inheritdoc/>
    public List<InfoContainer> GetAllEndpoints()
    {
        List<InfoContainer> devicesData = [];
        foreach (var device in GetAllDevices())
        {
            devicesData.Add(new InfoContainer(
                device.Id,
                device.Label,
                string.Empty,
                [],
                device.IsOnline)
            {
                Manufacturer = device.Manufacturer,
                Model = device.Model,
            });
        }

        return devicesData;
    }

    public InfoContainer GetEndpoint(string id)
    {
        var device = GetDevice(id);
        if (device == null) return InfoContainer.Empty;

        return new InfoContainer(
            device.Id,
            device.Label,
            string.Empty,
            [],
            device.IsOnline) { Manufacturer = device.Manufacturer, Model = device.Model };
    }

    private void RegisterHandlers()
    {
        foreach (var device in GetAllDevices())
        {
            device.ConnectionChanged += Device_ConnectionChanged;
            if (device is IRelayDevice relayDev)
            {
                relayDev.RelayChanged += RelayDev_RelayChanged;
            }
        }
    }

    private void RelayDev_RelayChanged(object? sender, GenericDualEventArgs<string, int> e)
    {
        var temp = EndpointRelayChanged;
        temp?.Invoke(this, e);
    }

    private void Device_ConnectionChanged(object? sender, GenericSingleEventArgs<string> e)
    {
        if (sender is not IEndpointDevice endpointDev) return;
        var temp = EndpointConnectionChanged;
        temp?.Invoke(
            this,
            new GenericDualEventArgs<string, bool>(endpointDev.Id, endpointDev.IsOnline));
    }
}
