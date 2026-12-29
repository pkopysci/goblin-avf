using System.Collections.ObjectModel;
using GoblinApplication.Base;
using goblin_tools.GenericEventArgs;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data.DisplayData;
using GoblinHardware.BaseDevice;
using GoblinHardware.DisplayDevices;
using GoblinHardware.Routable;
// ReSharper disable SuspiciousTypeConversion.Global

namespace GoblinApplication.DisplayControl;
/// <summary>
/// Display device control app.
/// </summary>
internal sealed class DisplayControlApp : BaseApp<IDisplayDevice, Display>, IDisplayControlApp
{
	private readonly IApplicationService _parent;
	private readonly List<DisplayInfoContainer> _displayInfo;

	/// <summary>
	/// Initializes a new instance of the <see cref="DisplayControlApp"/> class.
	/// </summary>
	/// <param name="devices">System collection of display control objects.</param>
	/// <param name="data">Configuration data for all displays in the system.</param>
	/// <param name="parent">The application control service for the system.</param>
	public DisplayControlApp(
		DeviceContainer<IDisplayDevice> devices,
		ReadOnlyCollection<Display> data,
		IApplicationService parent)
		: base(devices, data)
	{
		_parent = parent;
		List<DisplayInfoContainer> info = [];
		foreach (var display in data)
		{
			var device = devices.GetDevice(display.Id);
			if (device == null) continue;
			// TODO: Remove statically adding display routing behavior.
			List<DisplayInput> inputs =
			[
				new()
				{
					Id = $"{device.Id}-in{display.LecternInput}",
					InputNumber = display.LecternInput, Label = "Lectern", Tags = ["lectern"]
				},
				new()
				{
					Id = $"{device.Id}-in{display.StationInput}",
					InputNumber = display.StationInput, Label = "Station", Tags = ["station"]
				}
			];

			info.Add(new DisplayInfoContainer(display.Id, display.Label, display.Icon, display.Tags, display.HasScreen, device.IsOnline)
			{
				Inputs = inputs,
				Manufacturer = display.Manufacturer,
				Model = display.Model,
				SupportsChannelControls = device is IChannelControlDevice
			});
		}

		_displayInfo = info;
		RegisterHandlers();
	}

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, bool>>? DisplayPowerChange;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, bool>>? DisplayBlankChange;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, bool>>? DisplayFreezeChange;

	/// <inheritdoc/>
	public event EventHandler<GenericDualEventArgs<string, bool>>? DisplayConnectChange;

	/// <inheritdoc />
	public event EventHandler<GenericSingleEventArgs<string>>? DisplayInputChanged;

	/// <inheritdoc/>
	public bool DisplayBlankQuery(string id)
	{
		var found = GetDevice(id);
		return found is IVideoBlankDevice { BlankState: true };
	}

	/// <inheritdoc/>
	public bool DisplayFreezeQuery(string id)
	{
		var found = GetDevice(id);
		return found is IVideoFreezeDevice { FreezeState: true };
	}

	/// <inheritdoc/>
	public bool DisplayPowerQuery(string id)
	{
		var found = GetDevice(id);
		return found is { PowerState: true };
	}

	/// <inheritdoc/>
	public bool DisplayInputLecternQuery(string id)
	{
		var found = GetDevice(id);
		var foundData = GetDeviceInfo(id);
		if (found == null || foundData == null)
		{
			Logger.Error(
				LogServiceTypes.Application,
				LogDeviceTypes.Display,
				nameof(DisplayControlApp),
				$"DisplayInputLecternQuery({id}) - no device found with that ID.");
			return false;
		}

		if (found is not IVideoRoutable routable)
		{
			Logger.Error(
				LogServiceTypes.Application,
				LogDeviceTypes.Display,
				nameof(DisplayControlApp),
				$"DisplayInputLecternQuery({id}) - Target display does not implement IVideoRoutable.");
			return false;
		}

		return routable.GetCurrentVideoSource(1) == foundData.LecternInput;
	}

	/// <inheritdoc/>
	public bool DisplayInputStationQuery(string id)
	{
		var found = GetDevice(id);
		var foundData = GetDeviceInfo(id);
		if (found == null || foundData == null)
		{
			Logger.Error(
				LogServiceTypes.Application,
				LogDeviceTypes.Display,
				nameof(DisplayControlApp),
				$"DisplayInputStationQuery({id}) - no device found with that ID.");
			return false;
		}

		if (found is not IVideoRoutable routable)
		{
			Logger.Error(
				LogServiceTypes.Application,
				LogDeviceTypes.Display,
				nameof(DisplayControlApp),
				$"DisplayInputStationQuery({id}) - Target display does not implement IVideoRoutable.");
			return false;
		}

		return routable.GetCurrentVideoSource(1) == foundData.StationInput;
	}

	/// <inheritdoc/>
	public ReadOnlyCollection<DisplayInfoContainer> GetAllDisplayInfo()
	{
		return new ReadOnlyCollection<DisplayInfoContainer>(_displayInfo);
	}

	/// <inheritdoc/>
	public void LowerScreen(string displayId)
	{
		var found = Data.FirstOrDefault(x => x.Id == displayId);
		if (found != null)
		{
			_parent.PulseEndpointRelay(found.RelayController, found.ScreenDownRelay, 1800);
		}
	}

	/// <inheritdoc/>
	public void RaiseScreen(string displayId)
	{
		var found = Data.FirstOrDefault(x => x.Id == displayId);
		if (found != null)
		{
			_parent.PulseEndpointRelay(found.RelayController, found.ScreenUpRelay, 1800);
		}
	}

	/// <inheritdoc/>
	public void SetDisplayBlank(string id, bool newState)
	{
		var found = Devices.GetDevice(id);
		if (found is not IVideoBlankDevice blankable) return;
		if (newState)
		{
			blankable.VideoBlankOn();
		}
		else
		{
			blankable.VideoBlankOff();
		}
	}

	/// <inheritdoc/>
	public void SetDisplayFreeze(string id, bool state)
	{
		var found = Devices.GetDevice(id);
		if (found is not IVideoFreezeDevice freezable) return;
		if (state)
		{
			freezable.FreezeOn();
		}
		else
		{
			freezable.FreezeOff();
		}
	}

	/// <inheritdoc/>
	public void SetDisplayPower(string id, bool newState)
	{
		var found = Devices.GetDevice(id);
		if (found != null)
		{
			if (newState)
			{
				found.PowerOn();
			}
			else
			{
				found.PowerOff();
			}
		}
	}

	/// <inheritdoc/>
	public void SetInputLectern(string displayId)
	{
		var found = GetDevice(displayId);
		var info = GetDeviceInfo(displayId);
		if (found == null || info == null)
		{
			Logger.Error(
				LogServiceTypes.Application,
				LogDeviceTypes.Display,
				nameof(DisplayControlApp),
				$"SetInputLectern({displayId}) - No display with that Id found.");
			return;
		}

		if (found is IVideoRoutable routable)
		{
			Logger.Debug(
				LogServiceTypes.Application,
				LogDeviceTypes.Display,
				nameof(DisplayControlApp),
				$"SetInputLectern({displayId}) - lectern input index = {info.LecternInput}.");
			
			routable.RouteVideo((uint)info.LecternInput, 1);
		}
		else
		{
			Logger.Error(
				LogServiceTypes.Application,
				LogDeviceTypes.Display,
				nameof(DisplayControlApp),
				$"SetInputLectern({displayId}) - display Does not support input selection.");
		}
	}

	/// <inheritdoc/>
	public void SetInputStation(string displayId)
	{
		Logger.Debug(
			LogServiceTypes.Application,
			LogDeviceTypes.Display,
			nameof(DisplayControlApp),
			$"SetInputStation({displayId})");

		var found = GetDevice(displayId);
		var info = GetDeviceInfo(displayId);
		if (found == null || info == null)
		{
			Logger.Error(
				LogServiceTypes.Application,
				LogDeviceTypes.Display,
				nameof(DisplayControlApp),
				$"SetInputStation({displayId}) - no display with matching id found.");
			return;
		}

		if (found is IVideoRoutable routable)
		{
			routable.RouteVideo((uint)info.StationInput, 1);
		}
		else
		{
			Logger.Error(
				LogServiceTypes.Application,
				LogDeviceTypes.Display,
				nameof(DisplayControlApp),
				$"SetInputStation({displayId}) - Target display does not support input selection.");
		}
	}

	public void SetDisplayChannelUp(string displayId)
	{
		var found = GetDevice(displayId);
		if (found is not IChannelControlDevice tvDisplay) return;
		tvDisplay.ChannelUp();
	}

	public void SetDisplayChannelDown(string displayId)
	{
		var found = GetDevice(displayId);
		if (found is not IChannelControlDevice tvDisplay) return;
		tvDisplay.ChannelDown();
	}

	private void RegisterHandlers()
	{
		foreach (var display in GetAllDevices())
		{
			display.EnableReconnect = true;
			display.ConnectionChanged += Display_ConnectionChanged;
			display.PowerChanged += Display_PowerChanged;
			if (display is IVideoFreezeDevice freezable)
			{
				freezable.VideoFreezeChanged += Display_VideoFreezeChanged;
			}

			if (display is IVideoBlankDevice blankable)
			{
				blankable.VideoBlankChanged += Display_VideoBlankChanged;
			}
			
			if (display is IVideoRoutable routable)
			{
				routable.VideoRouteChanged += Display_RouteChanged;
			}
		}
	}

	private void Display_RouteChanged(object? sender, GenericDualEventArgs<string, uint> e)
	{
		var temp = DisplayInputChanged;
		temp?.Invoke(this, new GenericSingleEventArgs<string>(e.Arg1));
	}

	private void Display_PowerChanged(object? sender, GenericSingleEventArgs<string> genericSingleEventArgs)
	{
		if (sender is IDisplayDevice display)
		{
			Notify(DisplayPowerChange, display.Id, display.PowerState);
		}
	}

	private void Display_VideoBlankChanged(object? sender, GenericSingleEventArgs<string> genericSingleEventArgs)
	{
		if (sender is IDisplayDevice display)
		{
			Notify(DisplayBlankChange, display.Id, (display as IVideoBlankDevice)?.BlankState ?? false);
		}
	}

	private void Display_VideoFreezeChanged(object? sender, GenericSingleEventArgs<string> genericSingleEventArgs)
	{
		if (sender is IDisplayDevice display)
		{
			Notify(DisplayFreezeChange, display.Id, (display as IVideoFreezeDevice)?.FreezeState ?? false);
		}
	}

	private void Display_ConnectionChanged(object? sender, GenericSingleEventArgs<string> e)
	{
		if (sender is not IDisplayDevice display) return;

		var target = _displayInfo.FirstOrDefault(x => x.Id.Equals(display.Id));
		if (target != null) target.IsOnline = display.IsOnline;
		
		Notify(DisplayConnectChange, display.Id, display.IsOnline);
		if (display.IsOnline)
		{
			display.EnablePolling();
		}
	}

	private void Notify(EventHandler<GenericDualEventArgs<string, bool>>? evt, string id, bool data)
	{
		var temp = evt;
		temp?.Invoke(this, new GenericDualEventArgs<string, bool>(id, data));
	}
}
