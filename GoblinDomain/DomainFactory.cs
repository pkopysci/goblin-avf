using Newtonsoft.Json;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using GoblinDomain.Data;

namespace GoblinDomain;

/// <summary>
/// Help class for building an IDomain hardware provider service.
/// </summary>
public static class DomainFactory
{

	/// <summary>
	/// Attempt to create an IDomain object from the given configuration data.
	/// </summary>
	/// <param name="data">The serialized JSON data to parse.</param>
	/// <returns>
	/// A populated <see cref="DomainService"/> on success, or an empty default
	/// <see cref="DomainService"/> if deserialization fails.
	/// </returns>
	public static IDomainService CreateDomainFromJson(string data)
	{
		ArgumentException.ThrowIfNullOrEmpty(data, nameof(Data));
		try
		{
			Logger.Notice(
				LogServiceTypes.Domain,
				LogDeviceTypes.NotApplicable,
				nameof(CreateDomainFromJson),
				"Deserializing JSON configuration...");

			var service = JsonConvert.DeserializeObject<DataContainer>(data) ?? new DataContainer();

			Logger.Notice(
				LogServiceTypes.Domain,
				LogDeviceTypes.NotApplicable,
				nameof(CreateDomainFromJson),
				"Creating Domain service from configuration...");

			return new DomainService(service);
		}
		catch (Exception ex)
		{
			Logger.Error(
				LogServiceTypes.Domain,
				LogDeviceTypes.NotApplicable,
				nameof(CreateDomainFromJson),
				ex);

			return new DomainService();
		}
	}
}
