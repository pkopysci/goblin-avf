using Crestron.SimplSharpPro;
using goblin_tools.FileOps;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data.LightingData;
using GoblinHardware.Communication;
using GoblinHardware.EndpointDevices;

namespace GoblinHardware.LightingDevices;

/// <summary>
/// Factory class for creating lighting controller device objects from configuration data.
/// </summary>
internal static class LightingDeviceFactory
{
    /// <summary>
    /// Loads a lighting device driver plugin and initializes it from the given configuration data.
    /// </summary>
    /// <param name="data">Configuration data for the lighting controller to create.</param>
    /// <param name="processor">The host Crestron control system.</param>
    /// <param name="hwService">The hardware service that will manage the device.</param>
    /// <returns>The initialized lighting control object, or null if the driver could not be loaded.</returns>
    public static ILightingDevice? CreateLightingDevice(
        LightingInfo data,
        CrestronControlSystem processor,
        IInfrastructureService hwService)
    {
        var dllPath = DirectoryHelper.NormalizePath(data.Connection.Driver);
        var device = DriverLoader.LoadClassByInterface<ILightingDevice>(dllPath, data.ClassName, "ILightingDevice");

        if (device == null)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.NotApplicable,
                "LightingDeviceFactory.CreateLightingDevice()",
                $"Failed to create device {data.Id}");
            return null;
        }

        foreach (var scene in data.Scenes)
        {
            device.AddScene(scene.Id, scene.Label, scene.Index);
        }

        foreach (var zone in data.Zones)
        {
            device.AddZone(zone.Id, zone.Label, zone.Index);
        }
        
        SetSerialDeviceData(device, data, hwService);
        device.Initialize(
            data.Connection.Host,
            data.Connection.Port,
            data.Id,
            data.Label,
            data.Connection.Authentication.UserName,
            data.Connection.Authentication.Password,
            data.Tags);

        if (!string.IsNullOrEmpty(data.Manufacturer))
        {
            device.Manufacturer = data.Manufacturer;
        }

        if (!string.IsNullOrEmpty(data.Model))
        {
            device.Model = data.Model;
        }

        return device;
    }

    private static void SetSerialDeviceData(
        ILightingDevice device,
        LightingInfo data,
        IInfrastructureService hwService)
    {
        Logger.Debug(
            LogServiceTypes.Hardware,
            LogDeviceTypes.Lighting,
            nameof(LightingDeviceFactory),
            $"SetSerialDeviceData() - Attempting to add port {data.Connection.Port} on {data.Connection.Host}");

        if (device is not ISerialDevice serialDevice) return;
        var endpoint = hwService.Endpoints.GetDevice(data.Connection.Host);
        if (endpoint is not ISerialEndpoint serialEp)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Lighting,
                nameof(LightingDeviceFactory),
                $"SetSerialDeviceData() - Unable to find endpoint {data.Connection.Host} in the available endpoints.");
            return;
        }

        try
        {
            var port = serialEp.GetComPort(data.Connection.Port);
            if (port == null)
            {
                Logger.Error(
                    LogServiceTypes.Hardware,
                    LogDeviceTypes.Lighting,
                    nameof(LightingDeviceFactory),
                    $"Failed to find port on {data.Connection.Port} on endpoint {data.Connection.Host}"
                );
                return;
            }

            var commData = data.Connection.ComSpec;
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
                LogDeviceTypes.Lighting,
                nameof(LightingDeviceFactory),
                $"SetSerialDeviceData() - Attaching serial port {port.Id} to device {device.Id}");
            
            serialDevice.SetSerialControlPort(port);
        }
        catch (Exception e)
        {
            Logger.Error(
                LogServiceTypes.Hardware,
                LogDeviceTypes.Lighting,
                nameof(LightingDeviceFactory),
                $"SetSerialDeviceData() - Failed to get COM port: {e}");
        }
    }
}