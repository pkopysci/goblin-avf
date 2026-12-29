using Crestron.SimplSharpPro;
using goblin_tools.FileOps;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data.TransportDeviceData;
using GoblinHardware.BaseDevice;
using GoblinHardware.Communication;
using GoblinHardware.EndpointDevices;

// ReSharper disable SuspiciousTypeConversion.Global

namespace GoblinHardware.TransportDevices;

/// <summary>
/// Factory class for creating transport device control objects (cable boxes, Blu-ray players) from configuration data.
/// </summary>
internal static class TransportDeviceFactory
{
    /// <summary>
    /// Creates a cable box or satellite TV transport control object from the given configuration data.
    /// </summary>
    /// <param name="cableBoxData">Configuration data for the cable box device to create.</param>
    /// <param name="processor">The host Crestron control system.</param>
    /// <param name="hwService">The hardware service that will manage the device.</param>
    /// <returns>The initialized transport control object, or null if creation fails.</returns>
    public static ITransportDevice? CreateCableBox(
        CableBox cableBoxData,
        CrestronControlSystem processor,
        IInfrastructureService hwService)
    {
        Logger.Notice(
            LogServiceTypes.Hardware,
            LogDeviceTypes.Ctv,
            nameof(TransportDeviceFactory),
            $"{nameof(CreateCableBox)}() - Creating a CableBox with ID {cableBoxData.Id}");

        var path = DirectoryHelper.NormalizePath(cableBoxData.Connection.Driver);
        var device = DriverLoader.LoadClassByInterface<ITransportDevice>(
            path,
            cableBoxData.Connection.Transport,
            "ITransportDevice");

        if (device == null)
        {
            Logger.Notice(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Ctv,
                nameof(TransportDeviceFactory),
                $"{nameof(CreateCableBox)}() - Failed to create CableBox with ID {cableBoxData.Id}.");

            return device;
        }
        
        try
        {
            switch (device)
            {
                case IIrDevice irDevice:
                    if (!TryGetIrEndpoint(cableBoxData.Connection.Host, hwService, out var endpoint)) return device;
                    ConfigureIrDevice(cableBoxData.Connection.Port, irDevice, endpoint!);
                    break;
                case ISerialDevice serialDevice:
                {
                    if (!TryGetSerialEndpoint(cableBoxData.Connection.Host, hwService, out var comEndpoint)) return device;
                    ConfigureRs232Device(cableBoxData.Connection.Port, serialDevice, comEndpoint!);
                    break;
                }
                case ITcpDevice tcpDevice:
                    tcpDevice.SetTcpConnectionInfo(cableBoxData.Connection.Host, cableBoxData.Connection.Port);
                    break;
                default:
                    Logger.Error(
                        LogServiceTypes.Hardware,
                        LogDeviceTypes.Endpoint,
                        nameof(TransportDeviceFactory),
                        $"{nameof(CreateCableBox)}() - Unsupported device type for cable box {cableBoxData.Id}");
                    return device;
            }

            device.Initialize(cableBoxData.Id, cableBoxData.Label);

            if (!string.IsNullOrEmpty(cableBoxData.Manufacturer))
            {
                device.Manufacturer = cableBoxData.Manufacturer;
            }

            if (!string.IsNullOrEmpty(cableBoxData.Model))
            {
                device.Model = cableBoxData.Model;
            }

            return device;
        }
        catch (Exception e)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Ctv,
                "TransportDeviceFactory",
                e);

            return null;
        }
    }

    /// <summary>
    /// Creates a Blu-ray player transport control object from the given configuration data.
    /// </summary>
    /// <param name="blurayData">Configuration data for the Blu-ray device to create.</param>
    /// <param name="processor">The host Crestron control system.</param>
    /// <param name="hwService">The hardware service that will manage the device.</param>
    /// <returns>The initialized transport control object, or null if creation fails.</returns>
    public static ITransportDevice? CreateBluray(
        Bluray blurayData,
        CrestronControlSystem processor,
        IInfrastructureService hwService)
    {
        Logger.Notice(
            LogServiceTypes.Hardware,
            LogDeviceTypes.Bluray,
            "TransportDeviceFactory",
            $"Creating a Blu-ray with ID {blurayData.Id}");

        var path = DirectoryHelper.NormalizePath(blurayData.Connection.Driver);
        var device = DriverLoader.LoadClassByInterface<ITransportDevice>(
            path,
            blurayData.Connection.Transport,
            "ITransportDevice");

        if (device == null)
        {
            Logger.Notice(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Bluray,
                "TransportDeviceFactory",
                $"Failed to create Blu-ray with ID {blurayData.Id}.");

            return device;
        }

        try
        {
            switch (device)
            {
                case IIrDevice irDevice:
                    if (!TryGetIrEndpoint(blurayData.Connection.Host, hwService, out var endpoint)) return device;
                    ConfigureIrDevice(blurayData.Connection.Port, irDevice, endpoint!);
                    break;
                case ISerialDevice serialDevice:
                {
                    if (!TryGetSerialEndpoint(blurayData.Connection.Host, hwService, out var comEndpoint)) return device;
                    ConfigureRs232Device(blurayData.Connection.Port, serialDevice, comEndpoint!);
                    break;
                }
                case ITcpDevice tcpDevice:
                    tcpDevice.SetTcpConnectionInfo(blurayData.Connection.Host, blurayData.Connection.Port);
                    break;
                default:
                    Logger.Error(
                        LogServiceTypes.Hardware,
                        LogDeviceTypes.Bluray,
                        nameof(TransportDeviceFactory),
                        $"{nameof(CreateBluray)}() - Unsupported device type for Blu-ray {blurayData.Id}");
                    return device;
            }

            device.Initialize(blurayData.Id, blurayData.Label);

            if (!string.IsNullOrEmpty(blurayData.Manufacturer))
            {
                device.Manufacturer = blurayData.Manufacturer;
            }

            if (!string.IsNullOrEmpty(blurayData.Model))
            {
                device.Model = blurayData.Model;
            }
            return device;
        }
        catch (Exception e)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Bluray,
                "TransportDeviceFactory",
                e);

            return null;
        }
    }

    private static void ConfigureIrDevice(int port, IIrDevice device, IIrEndpoint endpoint)
    {
        var irPort = (endpoint as IIrEndpoint)?.GetIrPort(port);
        if (irPort == null)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Endpoint,
                "TransportDeviceFactory",
                $"{nameof(ConfigureIrDevice)}() - Unable to get IR port at index {port} on {(endpoint as IBaseDevice)!.Id}.");

            return;
        }

        device.SetIrPort(irPort);
    }

    private static void ConfigureRs232Device( int port, ISerialDevice device, ISerialEndpoint endpoint)
    {
        var serialPort = endpoint.GetComPort(port);
        if (serialPort == null)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Endpoint,
                nameof(TransportDeviceFactory),
                $"{nameof(ConfigureRs232Device)}() - Unable to get COM port at index {port} on {(endpoint as IBaseDevice)!.Id}.");

            return;
        }

        device.SetSerialControlPort(serialPort);
    }

    private static bool TryGetSerialEndpoint(string id, IInfrastructureService hwService, out ISerialEndpoint? endpoint)
    {
        endpoint = hwService.SerialEndpoints.GetDevice(id);
        if (endpoint == null)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Endpoint,
                "TransportDeviceFactory",
                $"{nameof(TryGetSerialEndpoint)}() - Failed to find an endpoint with ID {id}"
            );

            return false;
        }

        return true;
    }

    private static bool TryGetIrEndpoint(string id, IInfrastructureService hwService, out IIrEndpoint? endpoint)
    {
        endpoint = hwService.IrEndpoints.GetDevice(id);
        if (endpoint == null)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Endpoint,
                "TransportDeviceFactory",
                $"{nameof(TryGetIrEndpoint)}() - Failed to find an endpoint with ID {id}"
            );

            return false;
        }

        return true;
    }
}