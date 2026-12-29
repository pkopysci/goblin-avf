using System.Text;
using Crestron.SimplSharpPro.Fusion;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;

namespace GoblinUi.Fusion.DeviceUse;

/// <summary>
/// Device use message object for sending data to the fusion server.
/// </summary>
/// <remarks>
/// Instantiates a new instance of <see cref="FusionDeviceUse"/>.
/// </remarks>
/// <param name="fusion">The Crestron fusion connection object that will be used for communication.</param>
public class FusionDeviceUse(FusionRoom fusion) : IFusionDeviceUse
{
	private const string DeviceTag = "Source";
	private const string DisplayTag = "DISPLAY";
	private const string TimeTag = "TIME";

	private readonly FusionRoom _fusion = fusion;
	private readonly Dictionary<string, FusionDeviceData> _devices = [];
	private readonly Dictionary<string, FusionDeviceData> _displays = [];

    ///<inheritdoc/>
    public void AddDeviceToUseTracking(string id, string label)
	{
		ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));
		ArgumentException.ThrowIfNullOrEmpty(label, nameof(label));
		_devices.Add(id, new FusionDeviceData()
		{
			Id = id,
			Label = label,
			TypeTag = DeviceTag,
			StartTime = default,
		});
	}

	///<inheritdoc/>
	public void StartDeviceUse(string id)
	{
		if (_devices.TryGetValue(id, out var found))
		{
			found.StartTime = DateTime.Now;
		}
	}

	///<inheritdoc/>
	public void StopDeviceUse(string id)
	{
		if (!_devices.TryGetValue(id, out var found)) return;

		var useMinutes = CalculateUseTime(found);
		if (useMinutes <= 0) return;

		SendCommand(found, useMinutes, DeviceTag);
		found.StartTime = default;
	}

	///<inheritdoc/>
	public void AddDisplayToUseTracking(string id, string label)
	{
		ArgumentException.ThrowIfNullOrEmpty(id, nameof(id));
		ArgumentException.ThrowIfNullOrEmpty(label, nameof(label));
		_displays.Add(id, new FusionDeviceData()
		{
			Id = id,
			Label = label,
			TypeTag = DisplayTag,
			StartTime = default
		});
	}

	///<inheritdoc/>
	public void StartDisplayUse(string id)
	{
		if (_displays.TryGetValue(id, out var found))
		{
			found.StartTime = DateTime.Now;
		}
	}

	///<inheritdoc/>
	public void StopDisplayUse(string id)
	{
		if (!_displays.TryGetValue(id, out var found)) return;

		var useMinutes = CalculateUseTime(found);
		if (useMinutes <= 0) return;

		SendCommand(found, useMinutes, DisplayTag);
		found.StartTime = default;
	}

	private void SendCommand(FusionDeviceData device, int minutesUsed, string devType)
	{
		// USAGE||current-date||current-time||TIME||Source||Device-name||-||minutes-used||-||-||-||
		var now = DateTime.Now;
		var builder = new StringBuilder();
		builder.Append("USAGE||");
		builder.Append(now.Date.Year)
			.Append('-')
			.Append(now.Date.Month)
			.Append('-')
			.Append(now.Date.Day)
			.Append("||");

		builder.Append(now.Hour)
			.Append(':')
			.Append(now.Minute)
			.Append(':')
			.Append(now.Second)
			.Append("||");

		builder.Append(TimeTag + "||");
		builder.Append(devType + "||");
		builder.Append(device.Label + "||");
		builder.Append("-||");
		builder.Append(minutesUsed);
		builder.Append("||-||-||-||");

		Logger.Debug(
			LogServiceTypes.Presentation,
			LogDeviceTypes.UserInterface,
			nameof(FusionDeviceUse),
			$"Sending Command {builder} ");
		_fusion.DeviceUsage.InputSig.StringValue = builder.ToString();
	}

	private static int CalculateUseTime(FusionDeviceData device)
	{
		if (device.StartTime == default)
		{
			return 0;
		}

		try
		{
			var delta = DateTime.Now - device.StartTime;
			return (delta.Hours * 60) + delta.Minutes + (delta.Seconds >= 30 ? 1 : 0);
		}
		catch (Exception e)
		{
			Logger.Error(
				LogServiceTypes.Presentation,
				LogDeviceTypes.UserInterface,
				nameof(FusionDeviceUse),
				e);
			return 0;
		}
	}
}