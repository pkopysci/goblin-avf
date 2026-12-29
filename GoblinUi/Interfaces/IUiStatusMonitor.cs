using GoblinApplication.UserInterface;

namespace GoblinUi.Interfaces;

/// <summary>
/// Events, methods and properties for any interface that requires more detailed error information about other
/// user interfaces that are in the configuration. This is an optional interface for designs that require more data than
/// what is provided by <see cref="IErrorInterface"/>.
/// </summary>
public interface IUiStatusMonitor
{
    /// <summary>
    /// Update the UI with the current status of another interface implementation.
    /// </summary>
    /// <param name="userInterfaceData">The updated UI data including online/offline status.</param>
    void UpdateUserInterfaceStatus(UserInterfaceDataContainer userInterfaceData);
}