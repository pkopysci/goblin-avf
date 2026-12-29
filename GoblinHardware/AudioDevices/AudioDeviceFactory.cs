using Crestron.SimplSharpPro;
using goblin_tools.FileOps;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data.DspData;
using GoblinHardware.Redundancy;
// ReSharper disable SuspiciousTypeConversion.Global

namespace GoblinHardware.AudioDevices;

/// <summary>
/// Factory class for creating DSP audio device control objects from configuration data.
/// </summary>
internal static class AudioDeviceFactory
{
	/// <summary>
	/// Loads a DSP driver plugin and initializes it from the given configuration data.
	/// </summary>
	/// <param name="dspData">Configuration data for the DSP device to create.</param>
	/// <param name="parent">The host Crestron control system.</param>
	/// <param name="hwService">The hardware service that will manage the device.</param>
	/// <returns>The initialized DSP control object, or null if the driver could not be loaded.</returns>
	public static IDsp? CreateDspDevice(Dsp dspData, CrestronControlSystem parent, IInfrastructureService hwService)
	{
		Logger.Notice(
			LogServiceTypes.Hardware,
			LogDeviceTypes.Dsp,
			nameof(CreateDspDevice),
			$"AudioDeviceFactory.CreateDspDevice() - Creating DSP from plugin for {dspData.Id}");

		var path = DirectoryHelper.NormalizePath(dspData.Connection.Driver);
		var device = DriverLoader.LoadClassByInterface<IDsp>(
			path,
			dspData.Connection.Transport,
			"IDsp");

		if (device != null)
		{
			device.Initialize(
				dspData.Id,
				dspData.CoreId,
				dspData.Connection.Host,
				dspData.Connection.Port,
				dspData.Connection.Authentication.UserName,
				dspData.Connection.Authentication.Password);

			if (device is IRedundancySupport redundantDevice)
			{
				if (string.IsNullOrWhiteSpace(dspData.Connection.BackupHost) || dspData.Connection.BackupPort <= 0)
				{
					Logger.Warn(
						LogServiceTypes.Hardware,
						LogDeviceTypes.Dsp,
						nameof(AudioDeviceFactory),
						$"CreateDspDevice() - Device {dspData.Id} supports redundancy but BackupHost or BackupPort not provided.");
				}
				else
				{
					redundantDevice.SetBackupDeviceConnection(dspData.Connection.BackupHost, dspData.Connection.BackupPort);
				}
			}

			if (device is IDspLogicTriggerSupport supportsLogicTriggers)
			{
				foreach (var trigger in dspData.LogicTriggers)
				{
					supportsLogicTriggers.AddDspLogicTrigger(trigger.Id, trigger.TagName, trigger.Tags);
				}
			}

			foreach (var preset in dspData.Presets)
			{
				device.AddPreset(preset.Id, preset.Bank, preset.Index);
			}

			if (!string.IsNullOrEmpty(dspData.Manufacturer))
			{
				device.Manufacturer = dspData.Manufacturer;
			}

			if (!string.IsNullOrEmpty(dspData.Model))
			{
				device.Model = dspData.Model;
			}
		}
		else
		{
			Logger.Error(
				LogServiceTypes.Hardware,
				LogDeviceTypes.Dsp,
				nameof(CreateDspDevice),
				$"AudioDeviceFactory.CreateDspDevice() - Could not create DSP with ID {dspData.Id}");
		}

		return device;
	}
}
