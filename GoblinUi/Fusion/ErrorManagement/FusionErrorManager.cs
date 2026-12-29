using Crestron.SimplSharpPro.Fusion;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;

namespace GoblinUi.Fusion.ErrorManagement;

/// <summary>
/// Queue-based implementation of the IFusionErrorManager interface.
/// </summary>
internal class FusionErrorManager : IFusionErrorManager
{
    private Queue<FusionDeviceData> _offlineQueue;
    private FusionDeviceData? _currentNotice;
    private readonly FusionRoom _fusion;
    private readonly object _locker = new();

    /// <summary>
    /// Instantiate a new instance of <see cref="FusionErrorManager"/>.
    /// </summary>
    /// <param name="fusion">The root Fusion communication object.</param>
    public FusionErrorManager(FusionRoom fusion)
    {
        this._fusion = fusion;
        _offlineQueue = new Queue<FusionDeviceData>();
    }

    ///<inheritdoc/>
    public void AddOfflineDevice(string devId, string message)
    {
        ArgumentException.ThrowIfNullOrEmpty(devId, nameof(devId));
        ArgumentException.ThrowIfNullOrEmpty(message, nameof(message));

        lock (_locker)
        {
            try
            {
                if (_offlineQueue.Any(x => x.Id.Equals(devId, StringComparison.InvariantCulture)))
                {
                    Logger.Debug(
                        LogServiceTypes.Presentation,
                        LogDeviceTypes.UserInterface,
                        nameof(FusionErrorManager),
                        $"AddOfflineDevice() - duplicate ID found: {devId}");
                    return;
                }

                _offlineQueue.Enqueue(new FusionDeviceData() { Id = devId, Label = message });
                if (_currentNotice == null && _offlineQueue.Count == 1)
                {
                    SendNextError();
                }
            }
            catch (Exception e)
            {
                Logger.Error(
                    LogServiceTypes.Presentation,
                    LogDeviceTypes.UserInterface,
                    nameof(FusionErrorManager),
                    e);
            }
        }
    }

    ///<inheritdoc/>
    public void ClearOfflineDevice(string devId)
    {
        lock (_locker)
        {
            try
            {
                ArgumentException.ThrowIfNullOrEmpty(devId, nameof(devId));

                if (_offlineQueue.Any(x => x.Id.Equals(devId, StringComparison.InvariantCulture)))
                {
                    Logger.Debug(
                        LogServiceTypes.Presentation,
                        LogDeviceTypes.UserInterface,
                        nameof(FusionErrorManager),
                        $"Device error {devId} cleared.");
                }

                _offlineQueue = new Queue<FusionDeviceData>(_offlineQueue.Where(x =>
                    !x.Id.Equals(devId, StringComparison.InvariantCulture)));
                if (_currentNotice != null && _currentNotice.Id.Equals(devId, StringComparison.InvariantCulture))
                {
                    SendNextError();
                }
            }
            catch (Exception e)
            {
                Logger.Error(
                    LogServiceTypes.Presentation,
                    LogDeviceTypes.UserInterface,
                    nameof(FusionErrorManager),
                    e);
            }
        }
    }

    private void SendNextError()
    {
        if (_offlineQueue.Count > 0)
        {
            _currentNotice = _offlineQueue.Dequeue();
            var errorMessage = $"3:{_currentNotice.Label}";
            _fusion.ErrorMessage.InputSig.StringValue = errorMessage;
            Logger.Error(
                LogServiceTypes.Presentation,
                LogDeviceTypes.UserInterface,
                nameof(FusionErrorManager),
                $"Device Error EID: {_currentNotice.Id}, {errorMessage}");
        }
        else
        {
            Logger.Debug(
                LogServiceTypes.Presentation,
                LogDeviceTypes.UserInterface,
                nameof(FusionErrorManager),
                "Clearing errors.");
            _currentNotice = null;
            _fusion.ErrorMessage.InputSig.StringValue = "0:";
        }
    }
}