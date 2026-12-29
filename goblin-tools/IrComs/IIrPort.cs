namespace goblin_tools.IrComs;

/// <summary>
/// Minimum events, properties, and methods for any communication implementation that uses IR control.
/// </summary>
public interface IIrPort
{
    /// <summary>
    /// Event triggered whenever the IR port enable status changed, typically triggered by a call to Enable() or Disable().
    /// </summary>
    event EventHandler? EnableStatusChanged;
    
    /// <summary>
    /// True = the underlying IR control has completed its initialization/registration process, false = not yet registered.
    /// </summary>
    bool IsRegistered { get; }
    
    /// <summary>
    /// The unique ID of the port used for internal referencing.
    /// </summary>
    string Id { get; }
    
    /// <summary>
    /// True = the IR port is able to send commands, false = the device will not send commands.
    /// </summary>
    bool IsEnabled { get; }

    /// <summary>
    /// This will set IsEnabled to true and allow commands to be sent through the transmitter.
    /// EnableStatusChanged will also be triggered.
    /// </summary>
    void Enable();

    /// <summary>
    /// This will set IsEnabled to false and prevent commands form being sent through the transmitter.
    /// EnableStatusChanged will also be triggered.
    /// </summary>
    void Disable();

    /// <summary>
    /// Send a command through the IR transmitter for the given length of time.
    /// </summary>
    /// <param name="command">the IR command to send</param>
    /// <param name="pulseLength">the length of the pulse in milliseconds.</param>
    void Send(string command, int pulseLength);

    /// <summary>
    /// Run any internal registration required by the IR port implementation. This must set IsRegistered to true on success.
    /// </summary>
    void Register();

    /// <summary>
    /// Loads the IR configuration to the underlying IR port if it uses one, such as a Crestron IrOutputPort object.
    /// </summary>
    /// <param name="filePath">The full path to the Ir configuration file.</param>
    void LoadIrDriver(string filePath);
}