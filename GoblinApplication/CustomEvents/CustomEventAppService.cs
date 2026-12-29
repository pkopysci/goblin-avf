using System.Collections.ObjectModel;
using goblin_tools.GenericEventArgs;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;

namespace GoblinApplication.CustomEvents;
/// <summary>
/// An extension of the base ApplicationService class. This adds custom event features, such as entering and exiting a "theater mode" or other non-standard
/// system states.
/// </summary>
public abstract class CustomEventAppService : ApplicationService, ICustomEventAppService
{
	/// <summary>
	/// A collection of custom event tags and the action to invoke associated with them.
	/// </summary>
	protected Dictionary<string, Action<bool>> customEvents = [];

	/// <summary>
	/// A collection of event data objects associated with all supported event tags.
	/// </summary>
	protected Dictionary<string, CustomEventInfoContainer> events = [];

	/// <inheritdoc/>
	public event EventHandler<GenericSingleEventArgs<string>>? CustomEventStateChanged;

	/// <inheritdoc/>
	public virtual ReadOnlyCollection<CustomEventInfoContainer> QueryAllCustomEvents()
	{
		return new ReadOnlyCollection<CustomEventInfoContainer>(events.Values.ToList());
	}

	/// <inheritdoc/>
	public virtual void ChangeCustomEventState(string tag, bool state)
	{
		if (!customEvents.TryGetValue(tag, out var action))
		{
			Logger.Error(
				LogServiceTypes.Application,
				LogDeviceTypes.NotApplicable,
				nameof(CustomEventAppService),
				$"ChangeCustomEventState({tag}, {state}) - no matching tag found.");
			
			return;
		}

		action.Invoke(state);
	}

	/// <inheritdoc/>
	public virtual bool QueryCustomEventState(string tag)
	{
		if (events.TryGetValue(tag, out var eventData))
		{
			return eventData.IsActive;
		}
		
		Logger.Error(
			LogServiceTypes.Application,
			LogDeviceTypes.NotApplicable,
			nameof(CustomEventAppService),
			$"{nameof(QueryCustomEventState)}({tag}) - no matching tag found.");
		
		return false;
	}

	/// <summary>
	/// Triggers the CustomEventStateChanged event with the given tag.
	/// </summary>
	/// <param name="tag">The tag that will be sent to subscribers with the state change notice.</param>
	protected virtual void NotifyStateChange(string tag)
	{
		var temp = CustomEventStateChanged;
		temp?.Invoke(this, new GenericSingleEventArgs<string>(tag));
	}
}
