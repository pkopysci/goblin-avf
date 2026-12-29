namespace goblin_tools.Logging.LoggingTypes;

/// <summary>
/// Service types supported when creating a logging message.
/// </summary>
public enum LogServiceTypes
{
    /// <summary>
    /// Logging class is associated with the root entry point.
    /// </summary>
    ControlSystem = 0,
    /// <summary>
    /// Logging class is associated with the gcu-common-utils library.
    /// </summary>
    Common,
    /// <summary>
    /// Logging class is associated with the configuration service.
    /// </summary>
    Configuration,
    /// <summary>
    /// Logging class is associated with the domain/config data provider service.
    /// </summary>
    Domain,
    /// <summary>
    /// Logging class is associated with the hardware service. device control plugins should use this option.
    /// </summary>
    Hardware,
    /// <summary>
    /// Logging class is associated with application services. Application plugins should use this option.
    /// </summary>
    Application,
    /// <summary>
    /// Logging class is associated with the presentation service. Presentation service plugins should use this option.
    /// </summary>
    Presentation,
    /// <summary>
    /// Logging class is associated with user interface communication plugins.
    /// </summary>
    UiPlugin,
}