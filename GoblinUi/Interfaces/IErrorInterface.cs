namespace GoblinUi.Interfaces;

/// <summary>
/// Required events, methods, and properties for implementing a user interface that supports basic error reporting.
/// for more detailed error information, implement <see cref="IUiStatusMonitor"/>.
/// </summary>
public interface IErrorInterface
{
    /// <summary>
    /// Add an external error to the user interface. This is used when adding error notices that are thrown by the Presentation Service
    /// of the framework and not the Application Service.
    /// </summary>
    /// <param name="id">The unique id of the error to add.</param>
    /// <param name="message">The error message to display on the UI.</param>
    void AddDeviceError(string id, string message);

    /// <summary>
    /// Removes an existing error from the ui.
    /// </summary>
    /// <param name="id">The unique id of the error to remove.</param>
    void ClearDeviceError(string id);
}