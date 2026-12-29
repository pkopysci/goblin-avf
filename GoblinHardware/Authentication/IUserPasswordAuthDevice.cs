namespace GoblinHardware.Authentication;

/// <summary>
/// Interface for any hardware device that requires logging in with username/password authentication.
/// </summary>
public interface IUserPasswordAuthDevice
{
    /// <summary>
    /// Sets the username and password used when connecting to the device.
    /// This must be set before calling the BaseDevice.Initialize() method.
    /// </summary>
    /// <param name="username">The username used to connect.</param>
    /// <param name="password">The password used to connect.</param>
    public void SetUserAuthentication(string username, string password);
}