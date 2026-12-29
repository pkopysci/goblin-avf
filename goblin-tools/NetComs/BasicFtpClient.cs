using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using Renci.SshNet;

// ReSharper disable UnusedAutoPropertyAccessor.Global

namespace goblin_tools.NetComs
{
    /// <summary>
    /// Utility class for checking remote SFTP servers and downloading files. Uses either Username/password or SSH keys
    /// for connection.
    /// </summary>
    public class BasicFtpClient : IDisposable
    {
        private readonly SftpClient _client;
        private bool _disposed;

        /// <summary>
        /// Creates an instance of <see cref="BasicFtpClient"/> using a username and password for SFTP connection.
        /// </summary>
        /// <param name="host">The IP address or hostname of the SFTP server.</param>
        /// <param name="username">The username used to log into the SFTP server.</param>
        /// <param name="password">The password used to log into the SFTP server.</param>
        /// <exception cref="ArgumentException">If any argument is null or empty.</exception>
        public BasicFtpClient(string host, string username, string password)
        {
            ArgumentException.ThrowIfNullOrEmpty(host, nameof(host));
            ArgumentException.ThrowIfNullOrEmpty(username, nameof(username));
            ArgumentException.ThrowIfNullOrEmpty(password, nameof(password));

            _client = new SftpClient(host, username, password);
            LastErrorMessage = string.Empty;
        }

        /// <summary>
        /// Creates an instance of <see cref="BasicFtpClient"/> using a username and SSH key for SFTP connection.
        /// </summary>
        /// <param name="host">The IP address or hostname of the SFTP server.</param>
        /// <param name="username">The username used to log into the SFTP server.</param>
        /// <param name="sshKey">The private key used to authenticate with the server.</param>
        /// <exception cref="ArgumentException">If any argument is null or empty.</exception>
        public BasicFtpClient(string host, string username, PrivateKeyFile sshKey)
        {
            ArgumentException.ThrowIfNullOrEmpty(host, nameof(host));
            ArgumentException.ThrowIfNullOrEmpty(username, nameof(username));

            _client = new SftpClient(host, username, sshKey);
            LastErrorMessage = string.Empty;
        }

        /// <summary>Allows an object to try to free resources and perform other cleanup operations before it is reclaimed by garbage collection.</summary>
        ~BasicFtpClient()
        {
            Dispose(false);
        }

        /// <summary>
        /// Triggered when a response is received from the server after calling QueryFileNames() successfully.
        /// Response data will be stored in the FileNamesReceived property.
        /// </summary>
        public event EventHandler? FileQueryComplete;

        /// <summary>
        /// Triggered whenever there is an error querying, downloading, or connected to the SFTP server.
        /// Error information will be stored in the LastErrorMessage property.
        /// </summary>
        public event EventHandler? ErrorOccurred;

        /// <summary>
        /// Error information on the last error event.
        /// </summary>
        public string LastErrorMessage { get; private set; }

        /// <summary>
        /// A collection of file names (including extension) that were in the directory provided in the most recent
        /// call to QueryFileNames(). This will be empty if there are no files or QueryFileName() has not been called.
        /// </summary>
        public List<string> FileNamesReceived { get; private set; } = [];

        /// <summary>
        /// Gets a value indicating whether there is an active connection with the remote server.
        /// </summary>
        public bool IsConnected => _client.IsConnected;

        /// <summary>
        /// Attempts to connect to the remote SFTP server. Does nothing if the client is already connected.
        /// </summary>
        public void Connect()
        {
            if (_client.IsConnected) return;
            try
            {
                _client.Connect();
            }
            catch (Exception e)
            {
                LastErrorMessage = e.Message;
                ErrorOccurred?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Attempts to disconnect from the remote server. Does nothing if there is no active client connection.
        /// </summary>
        public void Disconnect()
        {
            if (!_client.IsConnected) return;
            _client.Disconnect();
        }

        /// <summary>
        /// Queries the remote server for the names and extensions of all files in the target directory. This will
        /// not store any responses that are subdirectories. Only file names are saved.
        /// Does nothing if there is no active connection.
        /// </summary>
        /// <param name="remoteDirectory">The full directory path on the remote server.</param>
        /// <exception cref="ArgumentException">If any argument is null or the empty string.</exception>
        public void QueryFileNames(string remoteDirectory)
        {
            ArgumentException.ThrowIfNullOrEmpty(remoteDirectory, nameof(remoteDirectory));

            if (!_client.IsConnected)
            {
                Logger.Warn(LogServiceTypes.Common, LogDeviceTypes.NotApplicable, "BasicFtpClient.QueryFileNames()",
                    "Client not connected.");
                return;
            }

            var allFiles = new List<string>();
            try
            {
                var fileObjs = _client.ListDirectory(remoteDirectory);

                allFiles.AddRange(from file in fileObjs where !file.IsDirectory select file.Name);
                FileNamesReceived = allFiles;
                FileQueryComplete?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                LastErrorMessage = ex.Message;
                ErrorOccurred?.Invoke(this, EventArgs.Empty);

            }
        }

        /// <summary>
        /// Downloads the given file from the remote server to the provided local directory and file name.
        /// Does nothing if there is not an active connection with the remote server.
        /// </summary>
        /// <param name="remoteFilePath">The full path to the file that will be downloaded, including file extension.</param>
        /// <param name="localFilePath">The full path to the local file that will be saved, including file extension.</param>
        /// <param name="ct">Token used to cancel the download.</param>
        /// <exception cref="ArgumentException">If any argument is null or the empty string.</exception>
        /// <exception cref="FileNotFoundException">If the remote file does not exist.</exception>
        public async Task DownloadFileAsync(string remoteFilePath, string localFilePath, CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrEmpty(remoteFilePath, nameof(remoteFilePath));
            ArgumentException.ThrowIfNullOrEmpty(localFilePath, nameof(localFilePath));

            if (!_client.IsConnected)
            {
                Logger.Error(LogServiceTypes.Common, LogDeviceTypes.NotApplicable, "BasicFtpClient.DownloadFileAsync()",
                    "SFTP Client is not connected.");
                return;
            }

            Logger.Notice(LogServiceTypes.Common, LogDeviceTypes.NotApplicable, "BasicFtpClient.DownloadFileAsync()",
                $"Downloading dependency {remoteFilePath}");

            if (!await _client.ExistsAsync(remoteFilePath, ct))
            {
                throw new FileNotFoundException($"Remote file not found: {remoteFilePath}");
            }

            await using var stream = new FileStream(localFilePath, FileMode.Create);
            await _client.DownloadFileAsync(remoteFilePath, stream, ct);
        }

        ///<inheritdoc />
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                if (_client.IsConnected)
                {
                    _client.Disconnect();
                }

                _client.Dispose();
            }

            _disposed = true;
        }


    }
}