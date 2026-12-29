// ReSharper disable SuspiciousTypeConversion.Global

using Crestron.SimplSharpPro;
using GoblinApplication;
using GoblinApplication.UserInterface;
using goblin_tools.FileOps;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinUi.Fusion;
using GoblinUi.Interfaces;

namespace GoblinUi;

/// <summary>
/// Helper class for creating presentation service objects.
/// </summary>
public static class PresentationServiceFactory
{
    /// <summary>
    /// Creates a full presentation service object that hooks into the application service events.
    /// </summary>
    /// <param name="appService">The base application service used to control business logic.</param>
    /// <param name="control">The control system entry point for this program.</param>
    /// <returns>A Presentation service that can be initialized for interacting with user interface hardware.</returns>
    public static IPresentationService CreatePresentationService(IApplicationService appService,
        CrestronControlSystem control)
    {
        try
        {
            var roomInfo = appService.GetRoomInfo();
            if (string.IsNullOrEmpty(roomInfo.PresentationServiceClass) ||
                string.IsNullOrEmpty(roomInfo.PresentationServiceLibrary))
            {
                return new PresentationService(appService, control);
            }

            var obj = DriverLoader.LoadClassByInterface<IPresentationService>(
                roomInfo.PresentationServiceLibrary,
                roomInfo.PresentationServiceClass,
                "IPresentationService",
                [appService, control]);

            if (obj == null)
            {
                Logger.Error(
                    LogServiceTypes.Presentation,
                    LogDeviceTypes.UserInterface,
                    nameof(PresentationServiceFactory),
                    $"Could not create {roomInfo.PresentationServiceClass} from {roomInfo.PresentationServiceLibrary}.");

                return new PresentationService(appService, control);
            }

            return obj;
        }
        catch (Exception e)
        {
            Logger.Error(
                LogServiceTypes.Presentation,
                LogDeviceTypes.UserInterface,
                nameof(PresentationServiceFactory),
                e);
            return new PresentationService(appService, control);
        }
    }

    internal static IUserInterface? CreateUserInterface(
        CrestronControlSystem parent,
        UserInterfaceDataContainer uiData,
        IApplicationService appService)
    {
        if (string.IsNullOrEmpty(uiData.ClassName) || string.IsNullOrEmpty(uiData.Library))
        {
            Logger.Error(
                LogServiceTypes.Presentation,
                LogDeviceTypes.UserInterface,
                nameof(PresentationServiceFactory),
                "UiData argument must contain ClassName and Library entries.");

            return null;
        }

        Logger.Debug(
            LogServiceTypes.Presentation,
            LogDeviceTypes.UserInterface,
            nameof(PresentationServiceFactory),
            $"CreateUserInterface() - Loading {uiData.Library}.{uiData.ClassName}");

        return CreateInterfaceFromPlugin(parent, uiData, appService);
    }

    internal static IFusionInterface CreateFusionService(
        IApplicationService appService,
        CrestronControlSystem parent)
    {
        var data = appService.GetFusionInterface();
        var fusion = new FusionInterface((uint)data.IpId, parent, data.Label, data.Id);
        foreach (var mic in appService.GetAudioInputChannels())
        {
            fusion.AddMicrophone(mic.Id, mic.Label, mic.Tags.ToArray());
        }

        foreach (var source in appService.GetAllAvSources())
        {
            fusion.AddAvSource(source.Id, source.Label, source.Tags.ToArray());
            fusion.AddDeviceToUseTracking(source.Id, source.Label);
        }

        foreach (var display in appService.GetAllDisplayInfo())
        {
            fusion.AddDisplayToUseTracking(display.Id, display.Label);
        }

        return fusion;
    }

    private static IUserInterface? CreateInterfaceFromPlugin(
        CrestronControlSystem parent,
        UserInterfaceDataContainer uiData,
        IApplicationService appService)
    {
        var device = DriverLoader.LoadClassByInterface<IUserInterface>(
            uiData.Library,
            uiData.ClassName,
            "IUserInterface");

        if (device == null)
        {
            Logger.Error(
                LogServiceTypes.Presentation,
                LogDeviceTypes.UserInterface,
                nameof(PresentationServiceFactory),
                $"CreateInterfaceFromPlugin() - Failed to create device with id {uiData.Id}.");

            return null;
        }

        device.SetUiData(uiData);
        (device as IUsesApplicationService)?.SetApplicationService(appService);
        (device as ICrestronUserInterface)?.SetCrestronControl(parent);
        return device;
    }
}
