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
/// Properties and methods for the Infrastructure service that provides hardware control.
/// </summary>
public interface IInfrastructureService : IDisposable
{
	/// <summary>
	/// Gets a collection of DSP devices that are configured in the system.
	/// </summary>
	DeviceContainer<IAudioControl> Dsps { get; }

	/// <summary>
	/// Gets a collection of AV Switching devices that are configured in the system.
	/// </summary>
	DeviceContainer<IAvSwitcher> AvSwitchers { get; }

	/// <summary>
	/// Gets a collection of display devices that are configured in the system.
	/// </summary>
	DeviceContainer<IDisplayDevice> Displays { get; }

	/// <summary>
	/// Gets a collection of endpoint (RMC-100, CEN-IO, etc.) that are configured in the system.
	/// </summary>
	DeviceContainer<IEndpointDevice> Endpoints { get; }

	/// <summary>
	/// RS-232 specific endpoints. This will contain all <see cref="Endpoints"/> that support RS-232
	/// as well as any other devices that allow RS-232 control ports, such as NVX encoders/decoders.
	/// </summary>
	public DeviceContainer<ISerialEndpoint> SerialEndpoints { get; }

	/// <summary>
	/// IR specific endpoints. This will contain all <see cref="Endpoints"/> that support IR
	/// as well as any other devices that allow RS-232 control ports, such as NVX encoders/decoders.
	/// </summary>
	public DeviceContainer<IIrEndpoint> IrEndpoints { get; }

	/// <summary>
	/// Gets a collection of cable box devices that are in the system configuration.
	/// </summary>
	DeviceContainer<ITransportDevice> CableBoxes { get; }
	
	/// <summary>
	/// Gets a collection of Blu-ray devices that are in the system configuration.
	/// </summary>
	DeviceContainer<ITransportDevice> Blurays { get; }

	/// <summary>
	/// Gets a collection of lighting controllers that are in the system configuration.
	/// </summary>
	DeviceContainer<ILightingDevice> LightingDevices { get; }

	/// <summary>
	/// Gets a collection of video wall controllers that are in the system configuration.
	/// </summary>
	DeviceContainer<IVideoWallDevice> VideoWallDevices { get; }
	
	/// <summary>
	/// Gets a collection of controllable cameras in the system configuration.
	/// </summary>
	DeviceContainer<ICameraDevice> CameraDevices { get; }
	
	/// <summary>
	/// Add a DSP control object to the current collection. Any DSP in the collection with
	/// a matching ID will be replaced.
	/// </summary>
	/// <param name="dsp">The DSP device to add or replace.</param>
	void AddDsp(Dsp dsp);

	/// <summary>
	/// Add an audio input or output channel to a DSP in the current collection. This will look for a DSP
	/// with a matching ID and then configure that device with the channel.
	/// </summary>
	/// <param name="channel">The channel data object used to configure the DSP control.</param>
	void AddAudioChannel(Channel channel);

	/// <summary>
	/// Add a display control object to the current collection. Any display in the collection with
	/// a matching ID will be replaced.
	/// </summary>
	/// <param name="display">The display device to add or replace.</param>
	void AddDisplay(Display display);

	/// <summary>
	/// Add an AV switcher control object to the current collection. Any AV switcher in the collection with
	/// a matching ID will be replaced.
	/// </summary>
	/// <param name="avSwitch">The AV switcher to add or replace.</param>
	/// <param name="routingData">The config data containing all inputs and outputs in the system.</param>
	void AddAvSwitch(MatrixData avSwitch, Routing routingData);

	/// <summary>
	/// Add an endpoint control object to the current collection. Any endpoint in the collection with
	/// a matching ID shall be replaced.
	/// 
	/// This method also adds the enpoint to SerialEndpoints and IrEndpoints if those interfaces are supported.
	/// Additional calls to <see cref="AddSerialEndpoint"/> and <see cref="AddIrEndpoint"/> are not necessary.
	/// </summary>
	/// <param name="endpointData">the endpoint data to add or replace.</param>
	void AddEndpoint(Endpoint endpointData);

	/// <summary>
	/// Add a device that implements <see cref="ISerialEndpoint"/> to the <see cref="SerialEndpoints"/> container.
	/// This DOES NOT add the device to <see cref="Endpoints"/> container.
	/// </summary>
	/// <param name="endpointData">The device being added.</param>
	/// <remarks>parameter 'endpointData' must also implement <see cref="IBaseDevice"/></remarks>
	void AddSerialEndpoint(ISerialEndpoint endpointData);

	/// <summary>
	/// Add a device that implements <see cref="IIrEndpoint"/> to the <see cref="IrEndpoints"/> container.
	/// This DOES NOT add the device to <see cref="Endpoints"/> container.
	/// </summary>
	/// <param name="endpointData">The device being added.</param>
	/// <remarks>parameter 'endpointData' must also implement <see cref="IBaseDevice"/></remarks>
	void AddIrEndpoint(IIrEndpoint endpointData);

	/// <summary>
	/// Add a cable box or satellite TV transport control object to the current collection. Any connection in the collection
	/// with a matching ID shall be replaced.
	/// </summary>
	/// <param name="cableBox">The cable box or Sat TV transport control config to add.</param>
	void AddCableBox(CableBox cableBox);
	
	/// <summary>
	/// Add a Blu-ray transport control object to the current collection. Any connection in the collection
	/// with a matching ID shall be replaced.
	/// </summary>
	/// <param name="bluray">The cable box or Sat TV transport control config to add.</param>
	void AddBluray(Bluray bluray);

	/// <summary>
	/// Add a lighting controller to the current collection. Any connection in the collection
	/// with a matching ID shall be replaced.
	/// </summary>
	/// <param name="lightingDevice">The lighting controller to add.</param>
	void AddLightingDevice(LightingInfo lightingDevice);
	
	/// <summary>
	/// Add a video wall controller to the current collection.
	/// </summary>
	/// <param name="videoWall">The config data for the video wall device to add.</param>
	void AddVideoWall(VideoWall videoWall);

	/// <summary>
	/// Add a camera controller to the current collection.
	/// </summary>
	/// <param name="cameraData">The config data for the camera device to add.</param>
	void AddCamera(Camera cameraData);

	/// <summary>
	/// Initialize all hardware connections and connect to the devices for control.
	/// </summary>
	void ConnectAllDevices();
}
