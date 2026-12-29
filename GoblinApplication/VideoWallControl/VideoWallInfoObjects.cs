using System.Collections.ObjectModel;
using GoblinApplication.AvRouting;
using GoblinApplication.Base;

// disabling because this is used by implementing plugins.
// ReSharper disable NotAccessedPositionalProperty.Global
// ReSharper disable ClassNeverInstantiated.Global

namespace GoblinApplication.VideoWallControl;

/// <summary>
/// Data object representing a single cell within a video wall layout.
/// </summary>
/// <remarks>
/// Instantiates a new instance of <see cref="VideoWallCellInfo"/>.
/// </remarks>
/// <param name="Id">The unique ID of the cell. Used for internal referencing.</param>
/// <param name="Label">The user-friendly name of the cell.</param>
/// <param name="Icon">The image tag used for referencing the UI icon.</param>
/// <param name="XPosition">The horizontal grid position of the cell within the layout.</param>
/// <param name="YPosition">The vertical grid position of the cell within the layout.</param>
/// <param name="SourceId">The unique ID of the AV source assigned to this cell.</param>
public record VideoWallCellInfo(
    string Id,
    string Label,
    string Icon,
    int XPosition,
    int YPosition,
    string SourceId);

/// <summary>
/// Data object representing a layout configuration for a video wall canvas.
/// </summary>
/// <remarks>
/// Instantiates a new instance of <see cref="VideoWallLayoutInfo"/>.
/// </remarks>
/// <param name="VideoWallControlId">The unique ID of the video wall controller this layout belongs to.</param>
/// <param name="Width">The number of horizontal grid columns in the layout.</param>
/// <param name="Height">The number of vertical grid rows in the layout.</param>
/// <param name="Id">The unique ID of the layout. Used for internal referencing.</param>
/// <param name="Label">The user-friendly name of the layout.</param>
/// <param name="Icon">The image tag used for referencing the UI icon.</param>
/// <param name="Cells">A collection of cell configurations that make up this layout.</param>
public record VideoWallLayoutInfo(
    string VideoWallControlId,
    int Width,
    int Height,
    string Id,
    string Label,
    string Icon,
    List<VideoWallCellInfo> Cells);

/// <summary>
/// Data object representing a video wall canvas and its available layouts.
/// </summary>
/// <remarks>
/// Instantiates a new instance of <see cref="VideoWallCanvasInfo"/>.
/// </remarks>
/// <param name="Id">The unique ID of the canvas. Used for internal referencing.</param>
/// <param name="Label">The user-friendly name of the canvas.</param>
/// <param name="StartupLayoutId">The unique ID of the layout to display on startup.</param>
/// <param name="MaxWidth">The maximum horizontal grid width of the canvas.</param>
/// <param name="MaxHeight">The maximum vertical grid height of the canvas.</param>
/// <param name="Layouts">A collection of layout configurations available for this canvas.</param>
public record VideoWallCanvasInfo(
    string Id,
    string Label,
    string StartupLayoutId,
    int MaxWidth,
    int MaxHeight,
    List<VideoWallLayoutInfo> Layouts);

/// <summary>
/// Data object for sending video wall information to subscribers.
/// </summary>
/// <remarks>
/// Instantiates a new instance of <see cref="VideoWallInfoContainer"/>.
/// </remarks>
/// <param name="id">The unique ID of the video wall controller. Used for internal referencing.</param>
/// <param name="label">The user-friendly name of the video wall controller.</param>
/// <param name="icon">The image tag used for referencing the UI icon.</param>
/// <param name="tags">A collection of custom tags used by the subscribed service.</param>
/// <param name="isOnline">true = the device is currently connected for communication, false = device offline (defaults to false)</param>
public class VideoWallInfoContainer(string id, string label, string icon, List<string> tags, bool isOnline = false)
    : InfoContainer(id, label, icon, tags, isOnline)
{
    /// <summary>
    /// Gets a collection of canvas configurations available on this video wall controller.
    /// </summary>
    public ReadOnlyCollection<VideoWallCanvasInfo> Canvases { get; init; } = new([]);

    /// <summary>
    /// Gets a collection of AV sources available for assignment to video wall cells.
    /// </summary>
    public ReadOnlyCollection<AvSourceInfoContainer> Sources { get; init; } = new([]);
}
