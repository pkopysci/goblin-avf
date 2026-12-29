using Crestron.SimplSharpPro;
using goblin_tools.FileOps;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data.EndpointData;
// ReSharper disable SuspiciousTypeConversion.Global

namespace GoblinHardware.EndpointDevices;

/// <summary>
/// Factory class used to build a hardware control interface for all endpoint types (relay, ir, rs-232, ect.)
/// </summary>
internal static class EndpointDeviceFactory
{

	/// <summary>
	/// Create a new Endpoint control interface from the given configuration data.
	/// </summary>
	/// <param name="ep">The Endpoint configuration data used to create the object.</param>
	/// <param name="processor">The host control system for interfacing with the endpoint.</param>
	/// <returns>A new Endpoint control object registered with the processor. Returns null on a failure.</returns>
	/// <exception cref="ArgumentNullException"> if any argument is null.</exception>
	public static IEndpointDevice? CreateEndpointDevice(Endpoint ep, CrestronControlSystem processor)
	{
		try
		{
			switch (ep.Class.ToUpper())
			{
				case "PROCESSOR":
					Logger.Notice(
						LogServiceTypes.Hardware,
						LogDeviceTypes.NotApplicable,
						"EndpointDeviceFactory.CreateEndpointDevice()",
						"Creating a processor-based endpoint.");

					var processorEp = new ProcessorEndpoint();
					processorEp.SetControlSystem(processor);
					processorEp.Initialize(ep);
					return processorEp;
				
				case "C2NIO":
					Logger.Notice(
						LogServiceTypes.Hardware,
						LogDeviceTypes.NotApplicable,
						"EndpointDeviceFactory.CreateEndpointDevice()",
						$"Creating a C2N-IO endpoint with ID {ep.Id}");
					
					var c2NioEndpoint = new C2NIoRelayDevice();
					c2NioEndpoint.SetControlSystem(processor);
					c2NioEndpoint.Initialize(ep);
					return c2NioEndpoint;
				
				case "CENIORY104":
					Logger.Notice(
						LogServiceTypes.Hardware,
						LogDeviceTypes.NotApplicable,
						"EndpointDeviceFactory.CreateEndpointDevice()",
						$"Creating a CEN-IO-RY104 endpoint with ID {ep.Id}");
					
					var relay104Endpoint = new CenIoRy401RelayDevice();
					relay104Endpoint.SetControlSystem(processor);
					relay104Endpoint.Initialize(ep);
					return relay104Endpoint;
				
				default:
					return LoadEndpointFromPlugin(ep, processor);
			}
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.NotApplicable,
				"EndpointDeviceFactory.CreateEndpointDevice()",
				$"Failed to create endpoint with id {ep.Id} - {e.Message}");
		}

		return null;
	}

	private static IEndpointDevice? LoadEndpointFromPlugin(Endpoint ep, CrestronControlSystem processor)
	{
		Logger.Debug(
			LogServiceTypes.Hardware,
			LogDeviceTypes.Endpoint,
			nameof(EndpointDeviceFactory),
			$"LoadEndpointFromPlugin() - {ep.Id}");

		try
		{
			var dllPath = DirectoryHelper.NormalizePath(ep.Library);
			var device = DriverLoader.LoadClassByInterface<IEndpointDevice>(
				dllPath,
				ep.Class,
				"IEndpointDevice");

			if (device == null)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Endpoint,
					nameof(EndpointDeviceFactory),
					$"Failed to create device {ep.Id}.");
				
				return null;
			}

			// TODO: device may be a TCP controlled device. Need to expose a way to set that information (host & port)
			if (device is ICrestronDevice crestronEndpoint)
			{
				crestronEndpoint.SetControlSystem(processor);
			}
			
			device.Initialize(ep);
			return device;
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Endpoint,
				nameof(EndpointDeviceFactory),
				$"LoadEndpointFromPlugin() - {ep.Id} - {e.Message}");
			
			return null;
		}
	}
}
