namespace GoblinDomain.Data;

/// <summary>
/// Server information data object for connecting to a remote SFTP server for dependencie
/// download.
/// </summary>
public record ServerInfo
{
    /// <summary>
    /// The remote server IP address or hostname.
    /// </summary>
    public string Host { get; init; } = string.Empty;

    /// <summary>
    /// The username used to login to the remote server
    /// </summary>
    public string User { get; init; } = string.Empty;

    /// <summary>
    /// The SSH key used to log into the remote server.
    /// </summary>
    public string Key { get; init; } = string.Empty;
}
