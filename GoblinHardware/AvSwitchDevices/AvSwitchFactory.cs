using Crestron.SimplSharpPro;
using goblin_tools.FileOps;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data.RoutingData;
using GoblinHardware.AvIpMatrix;
using GoblinHardware.Communication;
using GoblinHardware.EndpointDevices;

// ReSharper disable SuspiciousTypeConversion.Global

// ReSharper disable UnusedParameter.Local

namespace GoblinHardware.AvSwitchDevices;

/// <summary>
/// Factory class used to build a hardware control interface for all AV switching devices.
/// </summary>
internal static class AvSwitchFactory
{
    /// <summary>
    /// Attempts to create an Audio/video switcher hardware control based on the given configuration data.
    /// If the Model defined in the configuration data is not supported then null is returned.
    /// </summary>
    /// <param name="sources">The domain data containing all routable sources in the system.</param>
    /// <param name="destinations">The domain data containing all routable destinations in the system.</param>
    /// <param name="switchData">the deserialized AV switch configuration data.</param>
    /// <param name="processor">The host control system running this program.</param>
    /// <param name="hwService">The hardware control service that will contain the final control object.</param>
    /// <returns>The AV switch control if supported, null otherwise.</returns>
    public static IAvSwitcher? CreateAvSwitcher(
        List<Source> sources,
        List<Destination> destinations,
        MatrixData switchData,
        CrestronControlSystem processor,
        IInfrastructureService hwService)
    {
        return LoadSwitchDriver(sources, destinations, switchData, processor, hwService);
    }

    private static IAvSwitcher? LoadSwitchDriver(
        List<Source> sources,
        List<Destination> destinations,
        MatrixData switchData,
        CrestronControlSystem processor,
        IInfrastructureService hwService)
    {
        var path = DirectoryHelper.NormalizePath(switchData.Connection.Driver);

        var device = DriverLoader.LoadClassByInterface<IAvSwitcher>(
            path,
            switchData.ClassName,
            "IAvSwitcher");

        if (device == null)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.NotApplicable,
                nameof(CreateAvSwitcher),
                "LoadSwitchDriver() - Failed to create device. See error log for details.");
            return null;
        }

        if (device is ICrestronDevice crestronDevice)
        {
            crestronDevice.SetControlSystem(processor);
        }

        if (device is IAvIpMatrix deviceAsIpMatrix)
        {
            foreach (var source in sources)
            {
                deviceAsIpMatrix.AddEndpoint(
                    source.Id,
                    source.Tags,
                    source.Input,
                    AvIpEndpointTypes.Encoder,
                    processor);
            }

            foreach (var dest in destinations)
            {
                deviceAsIpMatrix.AddEndpoint(
                    dest.Id,
                    dest.Tags,
                    dest.Output,
                    AvIpEndpointTypes.Decoder,
                    processor);
            }
        }

        if (!string.IsNullOrEmpty(switchData.Manufacturer)) device.Manufacturer = switchData.Manufacturer;
        if (!string.IsNullOrEmpty(switchData.Model))device.Model = switchData.Model;
        
        SetSerialDeviceData(device, switchData, hwService);

        device.Initialize(
            switchData.Connection.Host,
            switchData.Connection.Port,
            switchData.Id,
            switchData.Label,
            switchData.Inputs,
            switchData.Outputs);

        return device;
    }

    private static void SetSerialDeviceData(IAvSwitcher device, MatrixData switchData, IInfrastructureService hwService)
    {
        Logger.Debug(
            LogServiceTypes.Hardware,
            LogDeviceTypes.Avr,
            nameof(CreateAvSwitcher),
            $"Attempting to add port {switchData.Connection.Port} on {switchData.Connection.Host} to device {device.Id}...");

        if (device is not ISerialDevice serialDevice) return;

        var endpoint = hwService.Endpoints.GetDevice(switchData.Connection.Host);
        if (endpoint is not ISerialEndpoint serialEp)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Avr,
                nameof(CreateAvSwitcher),
                $"Unable to find endpoint {switchData.Connection.Host} in the available endpoints.");

            return;
        }

        try
        {
            var port = serialEp.GetComPort(switchData.Connection.Port);
            if (port == null)
            {
                Logger.Error(
                    LogServiceTypes.Hardware,
                    LogDeviceTypes.Avr,
                    nameof(AvSwitchFactory),
                    $"Failed to find port on {switchData.Connection.Port} on endpoint {switchData.Connection.Host}"
                );
                return;
            }

            var commData = switchData.Connection.ComSpec;
            port.SetComSpec(
                commData.Protocol,
                commData.BaudRate,
                commData.DataBits,
                commData.StopBits,
                commData.Parity,
                commData.SwHandshake,
                commData.HwHandshake,
                false);

            Logger.Debug(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Avr,
                nameof(CreateAvSwitcher),
                $"attaching serial port {port.Id} to  device {device.Id}...");

            serialDevice.SetSerialControlPort(port);
        }
        catch (Exception e)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.NotApplicable,
                nameof(SetSerialDeviceData),
                $"Failed to get COM port: {e.Message}");
        }
    }
}
