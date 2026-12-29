using Crestron.SimplSharpPro;
using GoblinApplication.AudioControl;
using GoblinApplication.AvRouting;
using GoblinApplication.Base;
using GoblinApplication.DisplayControl;
using GoblinApplication.EndpointControl;
using GoblinApplication.LightingControl;
using GoblinApplication.SystemPower;
using GoblinApplication.TransportControl;
using GoblinApplication.UserInterface;
using goblin_tools.FileOps;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain;
using GoblinHardware;

namespace GoblinApplication;

/// <summary>
/// Helper class for creating an implementation of IApplicationService.
/// </summary>
public static class ApplicationControlFactory
{
	/// <summary>
	/// Creates the application service implementation and stores the hardware connections and control data.
	/// If there is no custom application service defined in the domain then the default application service will be created.
	/// </summary>
	/// <param name="hwService">The infrastructure implementation for controlling devices.</param>
	/// <param name="domain">The system configuration data provider.</param>
	/// <param name="parent">The base control system entry point for this program.</param>
	/// <returns>a populated application service that is ready for initialization.</returns>
	/// <exception cref="ArgumentNullException">if hwService or domain is null.</exception>
	public static IApplicationService? CreateAppService(
		IInfrastructureService hwService,
		IDomainService domain,
		CrestronControlSystem parent)
	{
		if (string.IsNullOrEmpty(domain.RoomInfo.Logic.AppServiceLibrary)
		    || string.IsNullOrEmpty(domain.RoomInfo.Logic.AppServiceClass))
		{
			Logger.Notice(
				LogServiceTypes.Application,
				LogDeviceTypes.NotApplicable,
				nameof(ApplicationControlFactory),
				"No application plugin found - loading default classroom behavior.");
			
			return LoadDefaultBehavior(hwService, domain, parent);
		}
		
		return LoadPluginBehavior(hwService, domain, parent);
	}

	internal static ISystemPowerApp CreateSystemPower()
	{
		return new SystemPowerApp();
	}

	internal static IDisplayControlApp CreateDisplayControl(IInfrastructureService hwService, IDomainService domain, IApplicationService appService)
	{
		return new DisplayControlApp(hwService.Displays, domain.Displays, appService);
	}

	internal static IEndpointControlApp CreateEndpointControl(IInfrastructureService hwService, IDomainService domain)
	{
		return new EndpointControlApp(hwService.Endpoints, domain.Endpoints);
	}

	internal static IAudioControlApp CreateAudioControl(IInfrastructureService hwService, IDomainService domain)
	{
		List<AudioChannelInfoContainer> dspInputs = [];
		List<AudioChannelInfoContainer> dspOutputs = [];
		var allPresets = new Dictionary<string, List<InfoContainer>>();
		foreach (var dsp in domain.Dsps)
		{
			List<InfoContainer> presets = [];
			foreach (var item in dsp.Presets)
			{
				List<string> tags =
				[
					dsp.Id
				];
				tags.AddRange(item.Tags);
				presets.Add(new InfoContainer(
					item.Id,
					$"{item.Bank}.{item.Index}",
					"",
					tags)
				);
			}

			allPresets.Add(dsp.Id, presets);
		}

		foreach (var channel in domain.AudioChannels)
		{
			if (channel.Tags.Contains("input"))
			{
				List<InfoContainer> zoneInfo = [];
				foreach (var zone in channel.ZoneEnableToggles)
				{
					zoneInfo.Add(new InfoContainer(zone.ZoneId, zone.Label, string.Empty, [zone.Tag]));
				}

				dspInputs.Add(new AudioChannelInfoContainer(channel.Id, channel.Label, channel.Icon, channel.Tags, zoneInfo));
			}
			else if (channel.Tags.Contains("output"))
			{
				List<InfoContainer> zoneInfo = [];
				foreach (var zone in channel.ZoneEnableToggles)
				{
					zoneInfo.Add(new InfoContainer(zone.ZoneId, zone.Label, string.Empty, [zone.Tag]));
				}

				dspOutputs.Add(new AudioChannelInfoContainer(channel.Id, channel.Label, channel.Icon, channel.Tags, zoneInfo));
			}
		}

		return new AudioControlApp(hwService.Dsps, dspInputs, dspOutputs, allPresets);
	}

	internal static IAvRoutingApp CreateRoutingControl(IInfrastructureService hwService, IDomainService domain, IApplicationService appService)
	{
		return new AvRoutingApp(hwService.AvSwitchers, domain);
	}

	internal static ILightingControlApp CreateLightingControl(IInfrastructureService hwService, IDomainService domain, IApplicationService appService)
	{
		return new LightingControlApp(hwService.LightingDevices, domain.Lighting, appService);
	}

	internal static List<UserInterfaceDataContainer> CreateUserInterfaceData(IDomainService domain)
	{
		List<UserInterfaceDataContainer> interfaces = [];
		foreach (var item in domain.UserInterfaces)
		{
			var ui = new UserInterfaceDataContainer(
				item.Id,
				domain.RoomInfo.RoomName,
				domain.RoomInfo.HelpContact,
				item.Id,
				item.Model,
				item.ClassName,
				item.Library,
				item.Sgd,
				item.DefaultActivity,
				item.IpId,
				item.Tags);

			foreach (var menuItem in item.Menu)
			{
				ui.AddMenuItem(new MenuItemDataContainer(
					menuItem.Id,
					menuItem.Label,
					menuItem.Icon,
					menuItem.Control,
					menuItem.SourceSelect,
					menuItem.Tags));
			}

			interfaces.Add(ui);
		}

		return interfaces;
	}

	internal static ITransportControlApp CreateTransportControl(IInfrastructureService hwService, IDomainService domain, IApplicationService appService)
	{
		return new TransportControlApp(hwService.CableBoxes, domain.CableBoxes, hwService.Blurays, domain.Blurays);
	}

	private static ApplicationService? LoadDefaultBehavior(IInfrastructureService hwService, IDomainService domain, CrestronControlSystem parent)
	{
		try
		{
			var appService = new ApplicationService();
			appService.Initialize(hwService, domain, parent);
			return appService;
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Application,
				LogDeviceTypes.NotApplicable,
				nameof(ApplicationControlFactory),
				$"LoadDefaultBehavior() - Failed to create application service: {e}");
			
			return null;
		}
	}

	private static IApplicationService? LoadPluginBehavior(IInfrastructureService hwService, IDomainService domain, CrestronControlSystem parent)
	{
		try
		{
			Logger.Notice(
				LogServiceTypes.Application,
				LogDeviceTypes.NotApplicable,
				nameof(ApplicationControlFactory),
				$"Creating application service {domain.RoomInfo.Logic.AppServiceClass} from {domain.RoomInfo.Logic.AppServiceLibrary}...");
			
			var service = DriverLoader.LoadClassByInterface<IApplicationService>(
				domain.RoomInfo.Logic.AppServiceLibrary,
				domain.RoomInfo.Logic.AppServiceClass,
				"IApplicationService");

			if (service == null)
			{
				Logger.Error(
					LogServiceTypes.Application,
					LogDeviceTypes.NotApplicable,
					nameof(ApplicationControlFactory),
					$"LoadPluginBehavior() - {domain.RoomInfo.Logic.AppServiceLibrary}.{domain.RoomInfo.Logic.AppServiceClass} not found. Loading default behavior.");

				return LoadDefaultBehavior(hwService, domain, parent);
			}
				
			service.Initialize(hwService, domain, parent);
			return service;
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Application,
				LogDeviceTypes.NotApplicable,
				nameof(ApplicationControlFactory),
				$"Failed to load application plugin. Loading defaults: {e.Message}");
			
			return LoadDefaultBehavior(hwService, domain, parent);
		}
	}
}