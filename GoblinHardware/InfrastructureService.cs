// ReSharper disable SuspiciousTypeConversion.Global

using Crestron.SimplSharpPro;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data.CameraData;
using GoblinDomain.Data.DisplayData;
using GoblinDomain.Data.DspData;
using GoblinDomain.Data.EndpointData;
using GoblinDomain.Data.LightingData;
using GoblinDomain.Data.RoutingData;
using GoblinDomain.Data.TransportDeviceData;
using GoblinDomain.Data.VideoWallData;
using GoblinHardware.AudioDevices;
using GoblinHardware.AvSwitchDevices;
using GoblinHardware.BaseDevice;
using GoblinHardware.CameraDevices;
using GoblinHardware.DisplayDevices;
using GoblinHardware.EndpointDevices;
using GoblinHardware.LightingDevices;
using GoblinHardware.TransportDevices;
using GoblinHardware.VideoWallDevices;

namespace GoblinHardware;

/// <summary>
/// Hardware management service for controlling real-world hardware devices.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="InfrastructureService"/> class.
/// </remarks>
/// <param name="controlSystem">A reference to the Crestron control processor running the system.</param>
public class InfrastructureService(CrestronControlSystem controlSystem) : IInfrastructureService
{
	private bool _isDisposed;

	/// <summary>
	/// Finalizes an instance of the <see cref="InfrastructureService"/> class.
	/// </summary>
	~InfrastructureService()
	{
		Dispose(false);
	}

	/// <inheritdoc/>
	public DeviceContainer<IAudioControl> Dsps { get; } = new();

	/// <inheritdoc/>
	public DeviceContainer<IAvSwitcher> AvSwitchers { get; } = new();

	/// <inheritdoc/>
	public DeviceContainer<IDisplayDevice> Displays { get; } = new();

	/// <inheritdoc/>
	public DeviceContainer<IEndpointDevice> Endpoints { get; } = new();

	/// <inheritdoc/>
	public DeviceContainer<ISerialEndpoint> SerialEndpoints { get; } = new();

	/// <inheritdoc/>
	public DeviceContainer<IIrEndpoint> IrEndpoints { get; } = new();

	/// <inheritdoc/>
	public DeviceContainer<ITransportDevice> CableBoxes { get; } = new();

	/// <inheritdoc/>
	public DeviceContainer<ITransportDevice> Blurays { get; } = new();

	/// <inheritdoc/>
	public DeviceContainer<ILightingDevice> LightingDevices { get; } = new();

	/// <inheritdoc/>
	public DeviceContainer<IVideoWallDevice> VideoWallDevices { get; } = new();

	/// <inheritdoc/>
	public DeviceContainer<ICameraDevice> CameraDevices { get; } = new();

	/// <inheritdoc/>
	/// <remarks>
	/// This will also add the device to <see cref="Dsps"/>, <see cref="IrEndpoints"/>, and <see cref="SerialEndpoints"/>
	/// if it supports those interfaces.
	/// </remarks>
	public void AddAvSwitch(MatrixData avSwitch, Routing routingData)
	{
		try
		{
			Logger.Notice(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Avr,
				nameof(InfrastructureService),
				$"Adding Av Switch {avSwitch.Id} To collection.");

			var device = AvSwitchFactory.CreateAvSwitcher(
				routingData.Sources,
				routingData.Destinations,
				avSwitch,
				controlSystem,
				this);

			if (device == null) return;
			AvSwitchers.AddDevice(avSwitch.Id, device);

			if (device is IAudioControl dspDevice)
			{
				Dsps.AddDevice(avSwitch.Id, dspDevice);
			}

			if (device is ISerialEndpoint serialEndpoint)
			{
				Logger.Debug(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Avr,
					nameof(InfrastructureService),
					$"{nameof(AddAvSwitch)}() - device {device.Id} implements ISerialEndpoint."
				);

				AddSerialEndpoint(serialEndpoint);
			}

			if (device is IIrEndpoint irEndpoint)
			{
				Logger.Debug(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Avr,
					nameof(InfrastructureService),
					$"{nameof(IIrEndpoint)}() - device {device.Id} implements IIrEndpoint."
				);		

				AddIrEndpoint(irEndpoint);
			}
		}
		catch (Exception ex)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Avr,
				nameof(InfrastructureService),
				$"{nameof(AddAvSwitch)}() - {ex}");
		}
	}

	/// <inheritdoc/>
	public void AddDisplay(Display display)
	{
		try
		{
			Logger.Notice(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Display,
				nameof(InfrastructureService),
				$"Adding  Display {display.Id} To collection.");

			var device = DisplayDeviceFactory.CreateDisplay(display, controlSystem, this);
			if (device != null)
			{
				Displays.AddDevice(display.Id, device);
			}

			// If display is also an audio control, add it to the collection of dsp devices.
			if (device is IAudioControl dspDisplay)
			{
				Dsps.AddDevice(display.Id, dspDisplay);
			}
		}
		catch (Exception ex)
		{
			Logger.Error(LogServiceTypes.Hardware,
				LogDeviceTypes.Display,
				nameof(InfrastructureService),
				ex);
		}
	}

	/// <inheritdoc/>
	public void AddDsp(Dsp dsp)
	{
		try
		{
			Logger.Notice(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Dsp,
				nameof(InfrastructureService),
				$"Adding DSP {dsp.Id} To collection.");

			var device = AudioDeviceFactory.CreateDspDevice(dsp, controlSystem, this);
			if (device != null)
			{
				Dsps.AddDevice(dsp.Id, device);
			}
		}
		catch (Exception ex)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Dsp,
				nameof(InfrastructureService),
				ex);
		}
	}

	/// <inheritdoc/>
	public void AddAudioChannel(Channel channel)
	{
		try
		{
			Logger.Notice(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Dsp,
				nameof(InfrastructureService),
				$"Adding audio channel {channel.Id} to DSP {channel.DspId}");
			var found = Dsps.GetDevice(channel.DspId);
			if (found == null)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Dsp,
					nameof(InfrastructureService),
					$"No dsp with ID {channel.DspId} found. Skipping channel {channel.Id}");
				return;
			}

			if (channel.Tags.Contains("input"))
			{
				found.AddInputChannel(
					channel.Id,
					channel.LevelControlTag,
					channel.MuteControlTag,
					channel.BankIndex,
					channel.LevelMax,
					channel.LevelMin,
					channel.RouterIndex,
					channel.Tags);
			}
			else if (channel.Tags.Contains("output"))
			{
				found.AddOutputChannel(
					channel.Id,
					channel.LevelControlTag,
					channel.MuteControlTag,
					channel.RouterControlTag,
					channel.RouterIndex,
					channel.BankIndex,
					channel.LevelMax,
					channel.LevelMin,
					channel.Tags);
			}
			else
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Dsp,
					nameof(InfrastructureService),
					$"Channel {channel.Id} does not contain 'input' or 'output' tags.");
			}

			if (found is IAudioZoneEnabler zoneController)
			{
				foreach (var zone in channel.ZoneEnableToggles)
				{
					zoneController.AddAudioZoneEnable(channel.Id, zone.ZoneId, zone.Tag);
				}
			}
		}
		catch (Exception ex)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Dsp,
				nameof(InfrastructureService),
				ex);
		}
	}

	/// <inheritdoc/>
	public void AddEndpoint(Endpoint endpointData)
	{
		try
		{
			Logger.Notice(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Endpoint,
				nameof(InfrastructureService),
				$"Adding endpoint {endpointData.Id} To collection.");

			var endpoint = EndpointDeviceFactory.CreateEndpointDevice(endpointData, controlSystem);
			if (endpoint == null) return;

			Endpoints.AddDevice(endpoint.Id, endpoint);

			if (endpoint is ISerialEndpoint serialEndpoint)
			{
				SerialEndpoints.AddDevice(endpoint.Id, serialEndpoint);
			}

			if (endpoint is IIrEndpoint irEndpoint)
			{
				IrEndpoints.AddDevice(endpoint.Id, irEndpoint);
			}

			endpoint.Register();
		}
		catch (Exception ex)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Endpoint,
				nameof(InfrastructureService),
				ex);
		}
	}

	/// <inheritdoc/>
	public void AddSerialEndpoint(ISerialEndpoint endpoint)
	{
		if (endpoint is not IBaseDevice baseEndpoint)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Endpoint,
				nameof(InfrastructureService),
				$"{nameof(AddSerialEndpoint)}() - endpoint must implement IBaseDevice."
			);

			return;
		}

		try
		{
			Logger.Debug(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Endpoint,
				nameof(InfrastructureService),
				$"{nameof(AddSerialEndpoint)}() - adding serial endpoint with id {baseEndpoint.Id}."
			);

			SerialEndpoints.AddDevice(baseEndpoint.Id, endpoint);
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Endpoint,
				nameof(InfrastructureService),
				e);
		}
	}

	/// <inheritdoc/>
	public void AddIrEndpoint(IIrEndpoint endpoint)
	{
		if (endpoint is not IBaseDevice baseEndpoint)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Endpoint,
				nameof(InfrastructureService),
				$"{nameof(AddIrEndpoint)}() - endpoint must implement IBaseDevice."
			);

			return;
		}

		try
		{
			Logger.Debug(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Endpoint,
				nameof(InfrastructureService),
				$"{nameof(AddIrEndpoint)}() - adding IR endpoint with id {baseEndpoint.Id}."
			);

			IrEndpoints.AddDevice(baseEndpoint.Id, endpoint);
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Endpoint,
				nameof(InfrastructureService),
				e);
		}
	}


	/// <inheritdoc/>
	public void AddCableBox(CableBox cableBox)
	{
		try
		{
			Logger.Notice(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Ctv,
				nameof(InfrastructureService),
				$"Adding cable box {cableBox.Id} to collection.");

			var device = TransportDeviceFactory.CreateCableBox(cableBox, controlSystem, this);
			if (device == null) return;
			CableBoxes.AddDevice(cableBox.Id, device);
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Ctv,
				nameof(InfrastructureService),
				e);
		}
	}

	/// <inheritdoc />
	public void AddBluray(Bluray bluray)
	{
		try
		{
			Logger.Notice(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Bluray,
				nameof(InfrastructureService),
				$"Adding Blu-ray {bluray.Id} to collection.");

			var device = TransportDeviceFactory.CreateBluray(bluray, controlSystem, this);
			if (device == null) return;
			Blurays.AddDevice(bluray.Id, device);
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Bluray,
				nameof(InfrastructureService),
				e);
		}
	}

	/// <inheritdoc/>
	public void AddLightingDevice(LightingInfo lighting)
	{
		try
		{
			var lightingObj = LightingDeviceFactory.CreateLightingDevice(lighting, controlSystem, this);
			if (lightingObj == null) return;
			LightingDevices.AddDevice(lighting.Id, lightingObj);
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Lighting,
				nameof(InfrastructureService),
				e);
		}
	}

	/// <inheritdoc/>
	public void AddVideoWall(VideoWall videoWall)
	{
		try
		{
			var videoWallObj = VideoWallFactory.CreateVideoWallDevice(videoWall, controlSystem, this);
			if (videoWallObj == null) return;
			VideoWallDevices.AddDevice(videoWallObj.Id, videoWallObj);
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.VideoWall,
				nameof(InfrastructureService),
				e);
		}
	}

	/// <inheritdoc/>
	public void AddCamera(Camera cameraData)
	{
		try
		{
			var device = CameraDeviceFactory.CreateCameraDevice(cameraData, controlSystem, this);
			if (device == null) return;
			CameraDevices.AddDevice(device.Id, device);
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Camera,
				nameof(InfrastructureService),
				e);
		}
	}

	/// <inheritdoc/>
	public void ConnectAllDevices()
	{
		foreach (var device in Dsps.GetAllDevices())
		{
			try
			{
				if (device is IDsp dsp)
				{
					dsp.Connect();
				}
			}
			catch (Exception e)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Dsp,
					nameof(InfrastructureService),
					$"ConnectAllDevices() - failed to Connect DSP: {e}");
			}
		}

		foreach (var display in Displays.GetAllDevices())
		{
			try
			{
				display.Connect();
			}
			catch (Exception e)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Display,
					nameof(InfrastructureService),
					$"ConnectAllDevices() - failed to Connect display: {e}");
			}
		}

		foreach (var endpoint in Endpoints.GetAllDevices())
		{
			try
			{
				endpoint.Connect();
			}
			catch (Exception e)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Endpoint,
					nameof(InfrastructureService),
					$"ConnectAllDevices() - failed to Connect endpoint: {e}");
			}
		}

		foreach (var rtr in AvSwitchers.GetAllDevices())
		{
			try
			{
				rtr.Connect();
			}
			catch (Exception e)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Avr,
					nameof(InfrastructureService),
					$"ConnectAllDevices() - failed to Connect AVR: {e}");
			}
		}

		foreach (var cableBox in CableBoxes.GetAllDevices())
		{
			try
			{
				cableBox.Connect();
			}
			catch (Exception e)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Ctv,
					nameof(InfrastructureService),
					$"ConnectAllDevices() - failed to Connect cable box: {e}");
			}
		}

		foreach (var lightingControl in LightingDevices.GetAllDevices())
		{
			try
			{
				lightingControl.Connect();
			}
			catch (Exception e)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Lighting,
					nameof(InfrastructureService),
					$"ConnectAllDevices() - failed to Connect Lighting device: {e}");
			}
		}

		foreach (var videoWallControl in VideoWallDevices.GetAllDevices())
		{
			try
			{
				videoWallControl.Connect();
			}
			catch (Exception e)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.VideoWall,
					nameof(InfrastructureService),
					$"ConnectAllDevices() - failed to Connect video wall device: {e}");
			}
		}

		foreach (var camera in CameraDevices.GetAllDevices())
		{
			try
			{
				camera.Connect();
			}
			catch (Exception e)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Camera,
					nameof(InfrastructureService),
					$"ConnectAllDevices() - failed to Connect camera device: {e}");
			}
		}

		foreach (var bluray in Blurays.GetAllDevices())
		{
			try
			{
				bluray.Connect();
			}
			catch (Exception e)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Bluray,
					nameof(InfrastructureService),
					$"ConnectAllDevices() - failed to Connect Blu-ray device: {e}");
			}
		}
	}

	/// <inheritdoc/>
	public void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (_isDisposed) return;
		if (disposing)
		{
			Dsps.Dispose();
			Displays.Dispose();
			AvSwitchers.Dispose();
			Endpoints.Dispose();
			LightingDevices.Dispose();
			VideoWallDevices.Dispose();
			CameraDevices.Dispose();
			Blurays.Dispose();
			CableBoxes.Dispose();
		}

		_isDisposed = true;
	}
}
