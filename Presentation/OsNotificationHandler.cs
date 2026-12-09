namespace OmniPans.Presentation;

// OS音量通知をデバウンスしてUI更新メッセージへ変換するハンドラ
public class OsNotificationHandler : IDisposable
{
    private readonly string _deviceId;
    private readonly UserInteractionTracker _userInteractionTracker;
    private readonly IMessenger _messenger;
    private readonly IDisposable _subscription;
    private readonly Subject<(float VolumeScalar, double? Pan)> _notificationSubject = new();
    private readonly int _gracePeriodMs;
    private bool _isDisposed;

    public OsNotificationHandler(
        string deviceId,
        WpfDispatcherService dispatcherService,
        UserInteractionTracker userInteractionTracker,
        IMessenger messenger,
        int debounceTimeMs,
        int gracePeriodMs)
    {
        _deviceId = deviceId;
        _userInteractionTracker = userInteractionTracker;
        _messenger = messenger;
        _gracePeriodMs = gracePeriodMs;

        _subscription = _notificationSubject
            .Throttle(TimeSpan.FromMilliseconds(debounceTimeMs))
            .ObserveOn(new DispatcherScheduler(dispatcherService.Dispatcher))
            .Subscribe(ProcessDebouncedNotification);
    }

    // ユーザー操作直後の猶予期間を除外してOS通知を受信
    public void HandleOsVolumeNotification(float newVolumeScalar, double? newPan)
    {
        long elapsedMilliseconds = (long)(DateTime.UtcNow - _userInteractionTracker.GetLastUserInteractionTime(_deviceId)).TotalMilliseconds;
        if (elapsedMilliseconds < _gracePeriodMs)
        {
            return;
        }
        _notificationSubject.OnNext((newVolumeScalar, newPan));
    }

    // デバウンス後のOS通知をメッセージ送信
    private void ProcessDebouncedNotification((float VolumeScalar, double? Pan) notification)
    {
        double newVolume = Math.Round(notification.VolumeScalar * 100.0);
        _messenger.Send(new OsVolumeChangedMessage(_deviceId, newVolume));

        if (notification.Pan.HasValue)
        {
            _messenger.Send(new OsPanChangedMessage(_deviceId, Math.Round(notification.Pan.Value)));
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed) return;
        if (disposing)
        {
            _subscription?.Dispose();
            _notificationSubject?.Dispose();
        }

        _isDisposed = true;
    }
}
