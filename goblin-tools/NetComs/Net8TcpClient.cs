using System.Net.Sockets;
using Crestron.SimplSharp;
using goblin_tools.GenericEventArgs;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;

namespace goblin_tools.NetComs;

/// <summary>
/// Reusable asynchronous TCP/IP client wrapper built on the .NET 8 <see cref="System.Net.Sockets.TcpClient"/>.
/// Exposes the same connect/disconnect/send/reconnect shape as goblin_tools' BasicTcpClient,
/// without depending on Crestron's socket API, so it can be dropped into any plugin that needs a
/// raw TCP transport.
/// </summary>
public class Net8TcpClient : IDisposable
{
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private TcpClient? _tcpClient;
    private NetworkStream? _stream;
    private CancellationTokenSource? _receiveCts;
    private Task? _receiveTask;
    private CTimer? _reconnectTimer;
    private bool _connected;
    private bool _userDisconnect;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="Net8TcpClient"/> class.
    /// This class does not check hostname formatting.
    /// </summary>
    /// <param name="hostname">The IP Address or hostname to connect with. Defaults to 'localhost'</param>
    /// <param name="port">The port number used to connect. Value = 0 - 65535, defaults to 80.</param>
    /// <param name="bufferSize">The size of the read buffer used when receiving data. Defaults to 1024.</param>
    /// <exception cref="ArgumentNullException">if 'hostname' is null or empty</exception>
    /// <exception cref="ArgumentException">if port is outside the range of 0-65535 or if bufferSize is less than 0.</exception>
    public Net8TcpClient(string hostname = "localhost", int port = 80, int bufferSize = 1024)
    {
        if (string.IsNullOrEmpty(hostname))
        {
            throw new ArgumentNullException(nameof(hostname),
                "Net8TcpClient.Ctor() - argument 'hostname' cannot be null or empty.");
        }

        if (port < 0 || port > 65535 || bufferSize < 0)
        {
            throw new ArgumentException(
                "Net8TcpClient.Ctor() - arguments 'port' and 'bufferSize' cannot be negative.");
        }

        Hostname = hostname;
        Port = port;
        BufferSize = bufferSize;
        ReconnectTime = 30000;
    }

    /// <summary>Allows an object to try to free resources and perform other cleanup operations before it is reclaimed by garbage collection.</summary>
    ~Net8TcpClient()
    {
        Dispose(false);
    }

    /// <summary>
    /// Triggered on a successful connection with the host.
    /// </summary>
    public event EventHandler? ClientConnected;

    /// <summary>
    /// Triggered each time a connection attempt fails. Data package contains the exception that caused the failure.
    /// </summary>
    public event EventHandler<GenericSingleEventArgs<Exception>>? ConnectionFailed;

    /// <summary>
    /// Triggered whenever the connection status changes outside of an explicit Connect()/Disconnect()
    /// call, e.g. an unexpected disconnect from the remote host.
    /// </summary>
    public event EventHandler? StatusChanged;

    /// <summary>
    /// Triggered whenever data is received from the server.
    /// </summary>
    public event EventHandler<GenericSingleEventArgs<byte[]>>? RxBytesReceived;

    /// <summary>
    /// The hostname or IP address set at object creation.
    /// </summary>
    public string Hostname { get; }

    /// <summary>
    /// Gets the port number being used for connection.
    /// </summary>
    public int Port { get; }

    /// <summary>
    /// Gets the buffer size used when reading data from the server. This is set at object creation.
    /// </summary>
    public int BufferSize { get; }

    /// <summary>
    /// Gets the most recent response from the server as an array of bytes.
    /// </summary>
    public byte[] RxBytes { get; private set; } = [];

    /// <summary>
    /// Gets the current connection status. True = client reports connected, false = client reports disconnected.
    /// </summary>
    public bool Connected => _connected;

    /// <summary>
    /// Gets or sets whether the client should auto-attempt a reconnect at the ReconnectTime interval
    /// after a connection failure or an unexpected disconnect.
    /// </summary>
    public bool EnableReconnect { get; set; }

    /// <summary>
    /// Gets or sets the time between reconnect attempts, in milliseconds.
    /// </summary>
    public int ReconnectTime { get; set; }

    /// <summary>
    /// Attempt to connect to the server. This will tear down and replace a currently active connection.
    /// </summary>
    public void Connect()
    {
        _userDisconnect = false;
        _ = ConnectAsync();
    }

    /// <summary>
    /// Disconnect from the server and reset the client to a clean state. Safe to call at any time,
    /// including when not currently connected.
    /// </summary>
    public void Disconnect()
    {
        _userDisconnect = true;
        TearDown();
    }

    /// <summary>
    /// Send a command to the server as a byte array. No action is taken if 'data' is empty or the
    /// client is not currently connected.
    /// </summary>
    /// <param name="data">The byte data to send to the server.</param>
    public void Send(byte[] data)
    {
        if (data.Length == 0 || !_connected) return;
        _ = SendAsync(data);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private async Task ConnectAsync()
    {
        TearDown();

        try
        {
            var client = new TcpClient();
            _tcpClient = client;
            await client.ConnectAsync(Hostname, Port).ConfigureAwait(false);

            _stream = client.GetStream();
            _connected = true;

            var cts = new CancellationTokenSource();
            _receiveCts = cts;
            _receiveTask = Task.Run(() => ReceiveLoopAsync(cts.Token));

            ClientConnected?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            _connected = false;
            ConnectionFailed?.Invoke(this, new GenericSingleEventArgs<Exception>(ex));

            if (EnableReconnect)
            {
                AttemptReconnect();
            }
        }
    }

    private async Task ReceiveLoopAsync(CancellationToken token)
    {
        var buffer = new byte[BufferSize];
        try
        {
            while (!token.IsCancellationRequested)
            {
                var stream = _stream;
                if (stream == null) break;

                var read = await stream.ReadAsync(buffer.AsMemory(0, BufferSize), token).ConfigureAwait(false);
                if (token.IsCancellationRequested) break;

                if (read == 0)
                {
                    HandleUnexpectedDisconnect();
                    break;
                }

                var data = new byte[read];
                Array.Copy(buffer, data, read);
                RxBytes = data;
                RxBytesReceived?.Invoke(this, new GenericSingleEventArgs<byte[]>(data));
            }
        }
        catch (OperationCanceledException)
        {
            // expected during Disconnect()/Dispose()/reconnect
        }
        catch (Exception ex)
        {
            if (!token.IsCancellationRequested)
            {
                Logger.Debug(
                    LogServiceTypes.Common,
                    LogDeviceTypes.NotApplicable,
                    nameof(Net8TcpClient),
                    $"ReceiveLoopAsync() - {ex.Message}");
                HandleUnexpectedDisconnect();
            }
        }
    }

    private void HandleUnexpectedDisconnect()
    {
        if (!_connected) return;

        _connected = false;
        _stream?.Dispose();
        _stream = null;
        _tcpClient?.Dispose();
        _tcpClient = null;

        StatusChanged?.Invoke(this, EventArgs.Empty);

        if (EnableReconnect && !_userDisconnect)
        {
            AttemptReconnect();
        }
    }

    private async Task SendAsync(byte[] data)
    {
        var stream = _stream;
        if (stream == null) return;

        await _sendLock.WaitAsync().ConfigureAwait(false);
        try
        {
            await stream.WriteAsync(data).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Logger.Error(
                LogServiceTypes.Common,
                LogDeviceTypes.NotApplicable,
                nameof(Net8TcpClient),
                $"SendAsync() - failed to send data: {ex.Message}");
            HandleUnexpectedDisconnect();
        }
        finally
        {
            _sendLock.Release();
        }
    }

    private void AttemptReconnect()
    {
        if (_userDisconnect) return;
        _reconnectTimer?.Dispose();
        _reconnectTimer = new CTimer(_ =>
        {
            if (_userDisconnect) return;
            _ = ConnectAsync();
        }, ReconnectTime);
    }

    private void TearDown()
    {
        _reconnectTimer?.Dispose();
        _reconnectTimer = null;

        _receiveCts?.Cancel();
        _receiveCts?.Dispose();
        _receiveCts = null;

        _stream?.Dispose();
        _stream = null;

        _tcpClient?.Dispose();
        _tcpClient = null;

        _connected = false;
    }

    private void Dispose(bool disposing)
    {
        if (_disposed) return;
        if (disposing)
        {
            _userDisconnect = true;
            TearDown();
            _sendLock.Dispose();
        }

        _disposed = true;
    }
}
