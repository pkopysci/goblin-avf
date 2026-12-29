using System.Globalization;
using Crestron.RAD.Common.Interfaces;
using Crestron.SimplSharp;
using Crestron.SimplSharpPro;
using GoblinHardware.Authentication;
using goblin_tools.FileOps;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data.DisplayData;
using GoblinDomain.Data.DriverData;
using GoblinHardware.Communication;
using GoblinHardware.EndpointDevices;

// ReSharper disable SuspiciousTypeConversion.Global

namespace GoblinHardware.DisplayDevices;

/// <summary>
/// Factory class for creating display control objects from configuration data.
/// </summary>
public static class DisplayDeviceFactory
{
	private const int WarmupCooldownTime = 30;
	
	/// <summary>
	/// Creates a display device control object from the given configuration data.
	/// </summary>
	/// <param name="displayData">Configuration data for the display to create.</param>
	/// <param name="processor">The root Crestron control system object.</param>
	/// <param name="hwService">The hardware service that will manage the device after creation.</param>
	/// <returns>A control object for the display, or null if an error occurs.</returns>
	public static IDisplayDevice? CreateDisplay(Display displayData, CrestronControlSystem processor, IInfrastructureService hwService)
	{
		Logger.Notice(
			LogServiceTypes.Hardware,
			LogDeviceTypes.NotApplicable,
			"DisplayDeviceFactory.CreateDisplay()",
			$"Creating display with ID {displayData.Id}");


		return displayData.Connection.Transport.Equals("TCP", StringComparison.OrdinalIgnoreCase) ?
			LoadCcdDisplay(displayData, processor, hwService) : 
			LoadPluginDisplay(displayData, processor, hwService);
	}

	private static CcdDisplayDevice? LoadCcdDisplay(Display displayData, CrestronControlSystem processor, IInfrastructureService hwService)
	{
		var transport = DriverLoader.GetTransportType(displayData.Connection.Transport);
		var driverPath = DirectoryHelper.NormalizePath(displayData.Connection.Driver);

		var device = DriverLoader.LoadDriverInstance<IBasicVideoDisplay>(
			driverPath,
			"IBasicVideoDisplay",
			transport);

		if (device == null)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.NotApplicable,
				"DisplayDeviceFactory.LoadCcdDisplay()",
				$"Failed to load driver for {displayData.Id}");
			
			return null;
		}

		if (device is IBasicVideoDisplay2 basicDisplayDevice)
		{
			SetUserAttributes(basicDisplayDevice, displayData.UserAttributes);
		}

		switch (device)
		{
			// warning disabled due to external CCD implementations being able to implement ITcp2 and IBasicVideoDisplay
			// ReSharper disable once SuspiciousTypeConversion.Global
			case ITcp2 tcpDevice2:
				tcpDevice2.Initialize(displayData.Connection.Host, displayData.Connection.Port);
				break;
			case ITcp tcpDevice:
				tcpDevice.Initialize(IPAddress.Parse(displayData.Connection.Host), displayData.Connection.Port);
				break;
			case ISerialComport:
				Logger.Warn(
					LogServiceTypes.Hardware,
					LogDeviceTypes.NotApplicable,
					"DisplayDeviceFactory.LoadCcdDisplay()",
					$"Serial drives for {displayData.Id} are not supported at this time.");
				break;
		}

		device.WarmUpTime = WarmupCooldownTime;
		device.CoolDownTime = WarmupCooldownTime;
		var ccd = new CcdDisplayDevice(device, displayData);
		ccd.Initialize(
			displayData.Connection.Host,
			displayData.Connection.Port,
			displayData.Label,
			displayData.Id);

		if (!string.IsNullOrEmpty(displayData.Manufacturer))
		{
			ccd.Manufacturer = displayData.Manufacturer;
		}

		if (!string.IsNullOrEmpty(displayData.Model))
		{
			ccd.Model = displayData.Model;
		}
		
		return ccd;
	}

	private static void SetUserAttributes(IBasicVideoDisplay2 driver, IEnumerable<UserAttribute> data)
	{
		try
		{
			foreach (var attribute in data)
			{
				switch (attribute.DataType.ToUpper(CultureInfo.InvariantCulture))
				{
					case "STRING":
						driver.SetUserAttribute(attribute.Id, attribute.Value);
						break;

					case "NUMBER":
						driver.SetUserAttribute(attribute.Id, ushort.Parse(attribute.Value));
						break;

					case "HEX":
						driver.SetUserAttribute(attribute.Id, ushort.Parse(attribute.Value, NumberStyles.HexNumber));
						break;

					case "BOOLEAN":
						driver.SetUserAttribute(attribute.Id, bool.Parse(attribute.Value));
						break;

					default:
						Logger.Error(
							LogServiceTypes.Hardware,
							LogDeviceTypes.NotApplicable,
							"DisplayDeviceFactory.SetUserAttribute()",
							$"Unknown data type encountered: {attribute.DataType}");
						break;
				}
			}
		}
		catch (FormatException ex)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.NotApplicable,
				"DisplayDeviceFactory.SetUserAttribute()",
				ex);
		}
	}

	private static IDisplayDevice? LoadPluginDisplay(Display displayData, CrestronControlSystem processor, IInfrastructureService hwService)
	{
		var driverPath = DirectoryHelper.NormalizePath(displayData.Connection.Driver);
		var device = DriverLoader.LoadClassByInterface<IDisplayDevice>(
			driverPath,
			displayData.Connection.Transport,
			"IDisplayDevice");

		if (device != null)
		{
			if (!string.IsNullOrEmpty(displayData.Manufacturer))
			{
				device.Manufacturer = displayData.Manufacturer;
			}

			if (!string.IsNullOrEmpty(displayData.Model))
			{
				device.Model = displayData.Model;
			}

			if (device is IWakeOnLanDevice wolDevice)
			{
				if (string.IsNullOrWhiteSpace(displayData.Connection.MacAddress))
				{
					Logger.Warn(
						LogServiceTypes.Hardware,
						LogDeviceTypes.Display,
						"DisplayDeviceFactory",
						$"LoadPluginDisplay() - Wake on Lan display {displayData.Id} is missing a Mac Address. WOL not set.");
				}
				else
				{
					wolDevice.SetWakeOnLanData(GetMacAddressData(displayData.Connection.MacAddress));
				}
			}

				if (device is ICrestronDevice crestronDisplay)
				{
					crestronDisplay.SetControlSystem(processor);
				}
				
				if (device is IUserPasswordAuthDevice upDevice)
				{
					upDevice.SetUserAuthentication(
						displayData.Connection.Authentication.UserName,
						displayData.Connection.Authentication.Password
					);
				}
				
				SetSerialDeviceData(device, displayData, hwService);
				
				device.Initialize(
					displayData.Connection.Host,
					displayData.Connection.Port,
					displayData.Label,
					displayData.Id);
			}
			else
			{
				Logger.Warn(
					LogServiceTypes.Hardware,
					LogDeviceTypes.NotApplicable,
					"DisplayDeviceFactory.LoadPluginDisplay()",
					$"Failed to load display from library for display id {displayData.Id}");
			}

		return device;
	}

	private static byte[] GetMacAddressData(string macAddress)
	{
		var data = new byte[6];
		try
		{
			var result = new char[macAddress.Length];
			for (var i = 0; i < macAddress.Length; i++)
			{
				var charToCheck = macAddress[i];
				result[i] = charToCheck is '-' or '_' or ' ' or ':' ? '.' : charToCheck;
			}

			var convertedString = new string(result);
			var octetStrings = convertedString.Split('.');
			
			if (octetStrings.Length < 6)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Display,
					nameof(DisplayDeviceFactory),
					$"GetMacAddressData() - Invalid MAC address: {convertedString}");

				return data;
			}

			for (var i = 0; i < 6; i++)
			{
				data[i] = Convert.ToByte(octetStrings[i], 16);
			}
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Display,
				"DisplayDeviceFactory",
				$"GetMacAddressData() - failed to parse Mac Address Data {macAddress}: {e}");
		}

		return data;
	}

	private static void SetSerialDeviceData(
		IDisplayDevice display,
		Display displayData,
		IInfrastructureService hwService)
	{
		Logger.Debug(
			LogServiceTypes.Hardware,
			LogDeviceTypes.Display,
			nameof(DisplayDeviceFactory),
			$"{nameof(SetSerialDeviceData)} - {displayData.Connection.Host}:{displayData.Connection.Port} - {displayData.Id}");

		if (display is not ISerialDevice serialDevice) return;
		
		var endpoint = hwService.Endpoints.GetDevice(displayData.Connection.Host);
		var serialEp = endpoint as ISerialEndpoint;

            // it's possible that the device is being controlled on an AV/IP endpoint with RS-232 support like NVX)
            serialEp ??= hwService.AvSwitchers.GetDevice(displayData.Connection.Host) as ISerialEndpoint;
            if (serialEp == null)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Display,
				nameof(DisplayDeviceFactory),
				$"{nameof(SetSerialDeviceData)} - Unable to find an endpoint with Id {displayData.Connection.Host}");

			return;
		}

		try
		{
			var port = serialEp.GetComPort(displayData.Connection.Port);
			if (port == null)
			{
				Logger.Error(
					LogServiceTypes.Hardware,
					LogDeviceTypes.Display,
					"DisplayDeviceFactory",
					$"SetSerialDeviceData() - could not get comport {displayData.Connection.Port} on device {displayData.Connection.Host}."
				);

				return;
			}
			
			var commData = displayData.Connection.ComSpec;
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
				LogDeviceTypes.Display,
				nameof(CreateDisplay),
				$"{nameof(SetSerialDeviceData)} - attaching serial port {port.Id} to  device {displayData.Id}...");
                
			serialDevice.SetSerialControlPort(port);
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Display,
				nameof(DisplayDeviceFactory),
				$"{nameof(SetSerialDeviceData)} - Failed to create COM port: {e.Message}."
				);
		}
	}
}
