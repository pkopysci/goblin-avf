using goblin_tools.GenericEventArgs;

namespace GoblinApplication;

/// <summary>
/// Required events, properties, and methods for a system that supports combinable spaces.
/// </summary>
public interface ICombinableApplicationService
{
    /// <summary>
    /// Trigger when rooms combine or uncombine
    /// </summary>
    event EventHandler CombinableStateChanged;

    /// <summary>
    /// Trigger when a room that is managed by a combinable application state changes between active/standby.
    /// Event args is the ID of the room that changed.
    /// </summary>
    event EventHandler<GenericSingleEventArgs<string>> CombinableRoomUseStateChanged;

    /// <summary>
    /// True = rooms are acting as one space (combined), false = rooms are acting as separate systems.
    /// </summary>
    bool IsCombined { get;}

    /// <summary>
    /// Request to change the room states to combined.
    /// </summary>
    void SetCombined();

    /// <summary>
    /// Request to change the room states to separated.
    /// </summary>
    void SetSeparated();

    /// <summary>
    /// Request to set an individual room to the "Active" state. This should only trigger a state change
    /// if the system is not combined.
    /// </summary>
    /// <param name="roomId">The unique ID of the room as set in the system configuration JSON.</param>
    void SetActiveByRoomId(string roomId);
    
    /// <summary>
    /// Request to set an individual room to the "Standby" state. This should only trigger a state change
    /// if the system is not combined.
    /// </summary>
    /// <param name="roomId">The unique ID of the room as set in the system configuration JSON.</param>
    void SetStandbyByRoomId(string roomId);

    /// <summary>
    /// Query the application service for the current room use status. Log an error to the logging system
    /// if no room is found with a matching ID.
    /// </summary>
    /// <param name="roomId">The unique ID of the room as set in the configuration.</param>
    /// <returns>The current use state of the target room or false if no room exists with the given Id.</returns>
    bool GetCombinableRoomUseState(string roomId);
}