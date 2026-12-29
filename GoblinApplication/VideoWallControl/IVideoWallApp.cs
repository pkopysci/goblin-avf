using System.Collections.ObjectModel;
using GoblinApplication.AvRouting;
using goblin_tools.GenericEventArgs;

namespace GoblinApplication.VideoWallControl;

/// <summary>
/// required events, methods, and properties for managing video wall devices.
/// </summary>
public interface IVideoWallApp
{
    /// <summary>
    /// Args package must be: Arg1 = controller id, Arg2 = canvas id.
    /// </summary>
    event EventHandler<GenericDualEventArgs<string, string>> VideoWallLayoutChanged;
    
    /// <summary>
    /// Args package must be:<br/>
    /// Arg1 - the id of the video wall controller that changed.<br/>
    /// Arg2 - the id of the canvas on the controller that changed.<br/>
    /// Arg3 - the id of the cell in the active layout that changed.
    /// </summary>
    event EventHandler<GenericTripleEventArgs<string, string, string>> VideoWallCellRouteChanged;
    
    /// <summary>
    /// Args package must be the id of the controller that changed.
    /// </summary>
    event EventHandler<GenericSingleEventArgs<string>> VideoWallConnectionStatusChanged;
    
    /// <summary>Query for all video walls in the system configuration.</summary>
    /// <returns>A collection of data objects representing all controllable video wall devices.</returns>
    ReadOnlyCollection<VideoWallInfoContainer> GetAllVideoWalls();
    
    /// <summary>Query for all available sources associated with the target video wall.</summary>
    /// <param name="controlId">the id of the video wall controller to query.</param>
    /// <returns>
    /// a collection of all source data available to the target video wall controller,
    /// or an empty list if no wall is found with a matching id.
    /// </returns>
    List<AvSourceInfoContainer> QueryAllVideoWallSources(string controlId);
    
    /// <summary>Query the target video wall connection state.</summary>
    /// <param name="controlId">the id of the video wall controller to query.</param>
    /// <returns>true = device is online, false = device is offline.</returns>
    bool QueryVideoWallConnectionStatus(string controlId);
    
    /// <summary>Query for the currently displays layout.</summary>
    /// <param name="controlId">the id of the video wall controller to query.</param>
    /// <param name="canvasId">The id of the canvas controlled by the video wall to query.</param>
    /// <returns>the id of the layout that is currently selected on the controller.</returns>
    string QueryActiveVideoWallLayout(string controlId, string canvasId);
    
    /// <summary>Query for the current routing status for the target layout and cell.</summary>
    /// <param name="controlId">the id of the video wall controller to query.</param>
    /// <param name="canvasId">The id of the canvas controlled by the video wall to query.</param>
    /// <param name="cellId">the id of the cell that is part of the active layout.</param>
    /// <returns>the id of the source currently routed to the cell/window.</returns>
    string QueryVideoWallCellSource(string controlId, string canvasId, string cellId);
    
    /// <summary>
    /// Send a request to the hardware service to select a new layout.
    /// </summary>
    /// <param name="controlId">the id of the video wall controller to change.</param>
    /// <param name="canvasId">The id of the canvas controlled by the video wall to change.</param>
    /// <param name="layoutId">the id of the new layout to set as active.</param>
    void SetActiveVideoWallLayout(string controlId, string canvasId, string layoutId);
    
    /// <summary>Send a command to change the source routed to a given cell.</summary>
    /// <param name="controlId">the id of the video wall controller to change.</param>
    /// <param name="canvasId">The id of the canvas controlled by the video wall to change.</param>
    /// <param name="cellId">The id of the cell/window in the active layout to change.</param>
    /// <param name="sourceId">the id of the video source to route to the cell/window.</param>
    void SetVideoWallCellRoute(string controlId, string canvasId, string cellId, string sourceId);
}