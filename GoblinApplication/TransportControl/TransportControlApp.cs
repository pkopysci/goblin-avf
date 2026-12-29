using System.Collections.ObjectModel;
using GoblinApplication.Base;
using goblin_tools.GenericEventArgs;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data.TransportDeviceData;
using GoblinHardware.BaseDevice;
using GoblinHardware.TransportDevices;
using Base_TransportFavorite = GoblinApplication.Base.TransportFavorite;

namespace GoblinApplication.TransportControl;

/// <summary>
/// Application object for managing all transport-controlled devices, such as Cable TV devices and Blu-ray players.
/// </summary>
public class TransportControlApp : ITransportControlApp
{
	private readonly ReadOnlyCollection<CableBox> _cableBoxData;
	private readonly DeviceContainer<ITransportDevice> _cableBoxes;
	private readonly ReadOnlyCollection<Bluray> _blurayData;
	private readonly DeviceContainer<ITransportDevice> _blurays;


	/// <summary>
	/// Creates a new instance of <see cref="TransportControlApp"/>.
	/// </summary>
	/// <param name="cableBoxes">All cable box hardware control objects in the system.</param>
	/// <param name="cableBoxData">Configuration data for the cable box control objects.</param>
	/// <param name="blurays">All Blu-ray devices in the system.</param>
	/// <param name="blurayData">Configuration data for the Blu-ray control objects.</param>
	public TransportControlApp(
		DeviceContainer<ITransportDevice> cableBoxes,
		ReadOnlyCollection<CableBox> cableBoxData,
		DeviceContainer<ITransportDevice> blurays,
		ReadOnlyCollection<Bluray> blurayData)
	{
		_cableBoxes = cableBoxes;
		_cableBoxData = cableBoxData;
		_blurayData = blurayData;
		_blurays = blurays;
		
		RegisterHandlers();
	}

	/// <inheritdoc />
	public event EventHandler<GenericDualEventArgs<string, bool>>? BlurayConnectionChanged; 
	
	/// <inheritdoc />
	public event EventHandler<GenericDualEventArgs<string, bool>>? CableBoxConnectionChanged; 

	/// <summary>Get a collection of data objects representing all available cable boxes in the system.</summary>
	/// <returns>A collection of data objects representing all controllable cable boxes in the system.</returns>
	public ReadOnlyCollection<TransportInfoContainer> GetAllCableBoxes()
	{
		List<TransportInfoContainer> boxes = [];
		foreach (var item in _cableBoxData)
		{
			var hardware = _cableBoxes.GetDevice(item.Id);
			if (hardware == null) continue;
			
			List<Base_TransportFavorite> favorites = [];
			foreach (var fav in item.Favorites)
			{
				favorites.Add(new Base_TransportFavorite(fav.Id, fav.Label));
			}

			var hardwareAsPlayback = hardware as IPlaybackTransports;
			var cableBox = new TransportInfoContainer(
				item.Id,
				item.Label,
				string.Empty,
				[],
				hardware is IColorButtonTransports,
				hardware.SupportsDiscretePower,
				favorites)
			{
				Manufacturer = item.Manufacturer,
				Model = item.Model,
				SupportsChannelControl = hardware is IChannelTransports,
				SupportsPlaybackControl = hardwareAsPlayback != null,
				SupportsEject = hardwareAsPlayback?.SupportsEject ?? false,
				SupportsRecord = hardwareAsPlayback?.SupportsRecord ?? false,
				SupportsDigitalCableControl = hardware is IDigitalCableTransports,
				IsOnline = hardware.IsOnline,
			};

			boxes.Add(cableBox);
		}

		return new ReadOnlyCollection<TransportInfoContainer>(boxes);
	}

	/// <inheritdoc />
	public ReadOnlyCollection<TransportInfoContainer> GetAllBlurays()
	{
		List<TransportInfoContainer> devices = [];
		foreach (var item in _blurayData)
		{
			var hardware = _blurays.GetDevice(item.Id);
			if (hardware == null) continue;
			var hwAsPlayback = hardware as IPlaybackTransports;
			var bluray = new TransportInfoContainer(
				item.Id,
				item.Label,
				string.Empty,
				[],
				hardware is IColorButtonTransports,
				hardware.SupportsDiscretePower,
				[])
			{
				Manufacturer = item.Manufacturer,
				Model = item.Model,
				SupportsChannelControl = hardware is IChannelTransports,
				SupportsPlaybackControl = hwAsPlayback != null,
				SupportsEject = hwAsPlayback?.SupportsEject ?? false,
				SupportsRecord = hwAsPlayback?.SupportsRecord ?? false,
				SupportsDigitalCableControl = hardware is IDigitalCableTransports,
				IsOnline = hardware.IsOnline,
			};
			
			devices.Add(bluray);
		}

		return new ReadOnlyCollection<TransportInfoContainer>(devices);
	}

	/// <inheritdoc />
	public TransportInfoContainer GetBluray(string id)
	{
		Logger.Debug(
			LogServiceTypes.Application,
			LogDeviceTypes.Bluray,
			nameof(TransportControlApp),
			$"GetBluray({id})");
		
		var device = _blurays.GetDevice(id);
		if (device == null)
		{
			return new TransportInfoContainer(
				string.Empty,
				string.Empty,
				string.Empty,
				[],
				false,
				false,
				[]); 
		}
		
		var hwAsPlayback = device as IPlaybackTransports;
		return new TransportInfoContainer(
			device.Id,
			device.Label,
			string.Empty,
			[],
			device.SupportsColorButtons,
			device.SupportsDiscretePower,
			[])
		{
			Manufacturer = device.Manufacturer,
			Model = device.Model,
			SupportsChannelControl = device is IChannelTransports,
			SupportsPlaybackControl = hwAsPlayback != null,
			SupportsEject = hwAsPlayback?.SupportsEject ?? false,
			SupportsRecord = hwAsPlayback?.SupportsRecord ?? false,
			IsOnline = device.IsOnline,
		};
	}

	/// <inheritdoc />
	public TransportInfoContainer GetCableBox(string id)
	{
		var device = _cableBoxes.GetDevice(id);
		if (device == null)
		{
			return new TransportInfoContainer(
				string.Empty,
				string.Empty,
				string.Empty,
				[],
				false,
				false,
				[]); 
		}
		
		var hwAsPlayback = device as IPlaybackTransports;
		return new TransportInfoContainer(
			device.Id,
			device.Label,
			string.Empty,
			[],
			device.SupportsColorButtons,
			device.SupportsDiscretePower,
			[])
		{
			Manufacturer = device.Manufacturer,
			Model = device.Model,
			SupportsChannelControl = device is IChannelTransports,
			SupportsPlaybackControl = hwAsPlayback != null,
			SupportsEject = hwAsPlayback?.SupportsEject ?? false,
			SupportsRecord = hwAsPlayback?.SupportsRecord ?? false,
			IsOnline = device.IsOnline,
		};
	}

	/// <inheritdoc />
	public void TransportPowerOn(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		target?.PowerOn();
	}

	/// <inheritdoc />
	public void TransportPowerOff(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		target?.PowerOff();
	}

	/// <inheritdoc />
	public void TransportPowerToggle(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);

		target?.PowerToggle();
	}

	/// <inheritdoc />
	public void TransportDial(string deviceId, string channel)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);

		if (target is not IChannelTransports tvDevice) return;
		foreach (var digit in channel)
		{
			if (digit >= 48 && digit <= 57)
			{
				tvDevice.Digit((ushort)char.GetNumericValue(digit));
			}
			else if (digit == '-')
			{
				tvDevice.Dash();
			}
		}
	}

	/// <inheritdoc />
	public void TransportDialFavorite(string deviceId, string favoriteId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target == null) return;
		
		var data = _cableBoxData.FirstOrDefault(x => x.Id.Equals(deviceId, StringComparison.InvariantCulture));
		var favorite = data?.Favorites.FirstOrDefault(x => x.Id.Equals(favoriteId, StringComparison.InvariantCulture));
		if (favorite == null)
		{
			return;
		}

		TransportDial(target.Id, favorite.Number);
	}

	/// <inheritdoc />
	public void TransportDash(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IChannelTransports tvDevice) return;
		tvDevice.Dash();
	}

	/// <inheritdoc />
	public void TransportChannelUp(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IChannelTransports tvDevice) return;
		tvDevice.ChannelUp();
	}

	/// <inheritdoc />
	public void TransportChannelDown(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IChannelTransports tvDevice) return;
		tvDevice.ChannelDown();
	}

	/// <inheritdoc />
	public void TransportPageUp(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IDigitalCableTransports digitalCableDevice) return;
		digitalCableDevice.PageUp();
	}

	/// <inheritdoc />
	public void TransportPageDown(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IDigitalCableTransports digitalCableDevice) return;
		digitalCableDevice.PageDown();
	}

	/// <inheritdoc />
	public void TransportGuide(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		target?.Guide();
	}

	/// <inheritdoc />
	public void TransportMenu(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IDigitalCableTransports digitalCableDevice) return;
		digitalCableDevice.Menu();
	}

	/// <inheritdoc />
	public void TransportInfo(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		target?.Info();
	}

	/// <inheritdoc />
	public void TransportExit(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		target?.Exit();
	}

	/// <inheritdoc />
	public void TransportBack(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		target?.Back();
	}

	/// <inheritdoc />
	public void TransportPlay(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IPlaybackTransports playbackDevice) return;
		playbackDevice.Play();
	}

	/// <inheritdoc />
	public void TransportPause(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IPlaybackTransports playbackDevice) return;
		playbackDevice.Pause();
	}

	/// <inheritdoc />
	public void TransportStop(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IPlaybackTransports playbackDevice) return;
		playbackDevice.Stop();
	}

	/// <inheritdoc />
	public void TransportRecord(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IPlaybackTransports playbackDevice) return;
		playbackDevice.Record();
	}

	/// <inheritdoc />
	public void TransportScanForward(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IPlaybackTransports playbackDevice) return;
		playbackDevice.ScanForward();
	}

	/// <inheritdoc />
	public void TransportScanReverse(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IPlaybackTransports playbackDevice) return;
		playbackDevice.ScanReverse();
	}

	/// <inheritdoc />
	public void TransportSkipForward(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IPlaybackTransports playbackDevice) return;
		playbackDevice.SkipForward();
	}

	/// <inheritdoc />
	public void TransportSkipReverse(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IPlaybackTransports playbackDevice) return;
		playbackDevice.SkipReverse();
	}

	/// <inheritdoc />
	public void TransportEject(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IPlaybackTransports playbackDevice) return;
		playbackDevice.Eject();
	}

	/// <inheritdoc />
	public void TransportNavUp(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		target?.NavUp();
	}

	/// <inheritdoc />
	public void TransportNavDown(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		target?.NavDown();
	}

	/// <inheritdoc />
	public void TransportNavLeft(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		target?.NavLeft();
	}

	/// <inheritdoc />
	public void TransportNavRight(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		target?.NavRight();
	}

	/// <inheritdoc />
	public void TransportRed(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IColorButtonTransports colorTransport) return;
		colorTransport.Red();
	}

	/// <inheritdoc />
	public void TransportGreen(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IColorButtonTransports colorTransport) return;
		colorTransport.Green();
	}

	/// <inheritdoc />
	public void TransportYellow(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IColorButtonTransports colorTransport) return;
		colorTransport.Yellow();
	}

	/// <inheritdoc />
	public void TransportBlue(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		if (target is not IColorButtonTransports colorTransport) return;
		colorTransport.Blue();
	}

	/// <inheritdoc />
	public void TransportSelect(string deviceId)
	{
		var target = _cableBoxes.ContainsDevice(deviceId) ? _cableBoxes.GetDevice(deviceId) : _blurays.GetDevice(deviceId);
		target?.Select();
	}

	private void RegisterHandlers()
	{
		foreach (var bluray in _blurays.GetAllDevices())
		{
			bluray.ConnectionChanged += BlurayOnConnectionChanged;
		}
		
		foreach (var ctv in _cableBoxes.GetAllDevices())
		{
			ctv.ConnectionChanged += CableBoxOnConnectionChanged;
		}
	}

	private void BlurayOnConnectionChanged(object? sender, GenericSingleEventArgs<string> e)
	{
		if (sender is not ITransportDevice transport) return;
		BlurayConnectionChanged?.Invoke(this, new GenericDualEventArgs<string, bool>(transport.Id, transport.IsOnline));
	}
	
	private void CableBoxOnConnectionChanged(object? sender, GenericSingleEventArgs<string> e)
	{
		if (sender is not ITransportDevice transport) return;
		CableBoxConnectionChanged?.Invoke(this, new GenericDualEventArgs<string, bool>(transport.Id, transport.IsOnline));
	}
}
