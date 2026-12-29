using Crestron.SimplSharpPro;

namespace GoblinUi.Interfaces;

/// <summary>
/// Events, methods, and properties for an user interface that requires access to the root control system and connection
/// IP-ID.
/// </summary>
public interface ICrestronUserInterface
{
    /// <summary>
    /// Sets the plugin connection information.
    /// </summary>
    /// <param name="control">The root entry point object that is used to establish a control connection.</param>
    public void SetCrestronControl(CrestronControlSystem control);
}