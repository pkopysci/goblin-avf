using Crestron.SimplSharpPro;
using goblin_tools.FileOps;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data.VideoWallData;

namespace GoblinHardware.VideoWallDevices;

/// <summary>
/// Factory class used to build a hardware control interface for video wall controllers.
/// </summary>
public static class VideoWallFactory
{

    /// <summary>
    /// Loads a video wall driver plugin and initializes it from the given configuration data.
    /// </summary>
    /// <param name="data">The configuration data for the video wall device.</param>
    /// <param name="processor">The root Crestron control system object.</param>
    /// <param name="hwService">The hardware service that will manage the device after instantiation.</param>
    /// <returns>The initialized video wall control object, or null if the driver could not be loaded.</returns>
    public static IVideoWallDevice? CreateVideoWallDevice(
        VideoWall data,
        CrestronControlSystem processor,
        IInfrastructureService hwService)
    {
        Logger.Notice(
            LogServiceTypes.Hardware,
            LogDeviceTypes.VideoWall,
            nameof(VideoWallFactory),
            $"Creating video wall with ID {data.Id}...");
        
        var path = DirectoryHelper.NormalizePath(data.Connection.Driver);
        var device = DriverLoader.LoadClassByInterface<IVideoWallDevice>(
            path,
            data.ClassName,
            "IVideoWallDevice");

        if (device == null)
        {
            Logger.Notice(
                LogServiceTypes.Hardware,
                LogDeviceTypes.VideoWall,
                nameof(VideoWallFactory),
                $"Failed to create device with ID {data.Id}.");
            return null;
        }

        // ReSharper disable once SuspiciousTypeConversion.Global
        if (device is ICrestronDevice crestronDevice)
        {
            crestronDevice.SetControlSystem(processor);
        }
        
        /*
        * TODO: If device is ISerialControlledDevice, get the endpoint.SerialPorts[data.Connection.Port]
        * and set the connection
        */
        
        device.Initialize(
            data.Connection.Host,
            data.Connection.Port,
            data.Id,
            data.Label,
            data.Connection.Authentication.UserName,
            data.Connection.Authentication.Password);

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
}