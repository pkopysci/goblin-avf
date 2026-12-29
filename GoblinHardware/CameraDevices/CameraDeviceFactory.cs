using Crestron.SimplSharpPro;
using goblin_tools.FileOps;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data.CameraData;
// ReSharper disable SuspiciousTypeConversion.Global

namespace GoblinHardware.CameraDevices;

/// <summary>
/// Factory class for creating PTZ camera device control objects from configuration data.
/// </summary>
internal static class CameraDeviceFactory
{
    /// <summary>
    /// Loads a camera driver plugin and initializes it from the given configuration data.
    /// </summary>
    /// <param name="cameraData">Configuration data for the camera device to create.</param>
    /// <param name="controlSystem">The host Crestron control system.</param>
    /// <param name="hwService">The hardware service that will manage the device.</param>
    /// <returns>The initialized camera control object, or null if the driver could not be loaded.</returns>
    internal static ICameraDevice? CreateCameraDevice(
    Camera cameraData,
    CrestronControlSystem controlSystem,
    IInfrastructureService hwService)
    {
        var dllPath = DirectoryHelper.NormalizePath(cameraData.Connection.Driver);
        var device = DriverLoader.LoadClassByInterface<ICameraDevice>(dllPath, cameraData.ClassName, "ICameraDevice");

        if (device == null)
        {
            Logger.Notice(
                LogServiceTypes.Hardware,
                LogDeviceTypes.NotApplicable,
                nameof(CameraDeviceFactory),
                $"CreateCameraDevice() - Failed to create device {cameraData.Id}.");
            
            return null;
        }
        
        device.Initialize(cameraData.Connection.Host,
            cameraData.Connection.Port,
            cameraData.Id,
            cameraData.Label,
            cameraData.Connection.Authentication.UserName,
            cameraData.Connection.Authentication.Password);

        if (device is IPresetDevice presetCam)
        {
            List<CameraPreset> presets = [];
            foreach (var preset in cameraData.Presets)
            {
                presets.Add(new CameraPreset() {Id = preset.Id, Number = preset.Number});
            }
            presetCam.SetPresetData(presets);
        }
        
        if (!string.IsNullOrEmpty(cameraData.Manufacturer))
        {
            device.Manufacturer = cameraData.Manufacturer;
        }

        if (!string.IsNullOrEmpty(cameraData.Model))
        {
            device.Model = cameraData.Model;
        }

        return device;
    }
}