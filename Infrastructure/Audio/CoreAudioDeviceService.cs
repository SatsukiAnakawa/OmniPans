namespace OmniPans.Infrastructure.Audio;

// NAudio経由でCore Audio APIアクセスとデバイス変更通知を提供
[SupportedOSPlatform("windows")]
public class CoreAudioDeviceService : IMMNotificationClient, IDisposable
{
    private readonly ILogger<CoreAudioDeviceService> _logger;
    private readonly MMDeviceEnumerator? _deviceEnumerator;
    private readonly bool _notificationCallbackRegistered = false;
    private bool _isDisposed;

    public event EventHandler<string>? DeviceAdded;
    public event EventHandler<string>? DeviceRemoved;
    public event EventHandler<DeviceStateChangedArgs>? DeviceStateChanged;
    public event EventHandler<DefaultDeviceChangedArgs>? DefaultDeviceChanged;
    public event EventHandler<DevicePropertyChangedArgs>? DevicePropertyChanged;

    public CoreAudioDeviceService(ILogger<CoreAudioDeviceService> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;

        try
        {
            _deviceEnumerator = new MMDeviceEnumerator();
            _deviceEnumerator.RegisterEndpointNotificationCallback(this);
            _notificationCallbackRegistered = true;
            _logger.LogInformation("CoreAudioDeviceService 初期化、通知コールバック登録完了。");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MMDeviceEnumerator の初期化またはコールバック登録失敗。");
        }
    }

    public IEnumerable<MMDevice> GetActiveRenderDevices()
    {
        if (_deviceEnumerator is null)
        {
            _logger.LogWarning("GetActiveRenderDevices呼び出し時、MMDeviceEnumerator未初期化。");
            return Enumerable.Empty<MMDevice>();
        }
        try
        {
            var devices = _deviceEnumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active).ToList();
            _logger.LogDebug("アクティブなレンダリングデバイス {DeviceCount} 件取得。", devices.Count);
            return devices;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "アクティブなレンダリングデバイスの列挙中にエラー発生。");
            return Enumerable.Empty<MMDevice>();
        }
    }

    public MMDevice? GetDeviceById(string deviceId)
    {
        ArgumentException.ThrowIfNullOrEmpty(deviceId);
        if (_deviceEnumerator is null)
        {
            _logger.LogWarning("GetDeviceById呼び出し時、MMDeviceEnumerator未初期化。");
            return null;
        }
        try
        {
            return _deviceEnumerator.GetDevice(deviceId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ID '{DeviceId}' のデバイス取得中にエラー発生。", deviceId);
            return null;
        }
    }

    void IMMNotificationClient.OnDeviceStateChanged(string deviceId, DeviceState newState) => DeviceStateChanged?.Invoke(this, new(deviceId, newState));
    void IMMNotificationClient.OnDeviceAdded(string pwstrDeviceId) => DeviceAdded?.Invoke(this, pwstrDeviceId);
    void IMMNotificationClient.OnDeviceRemoved(string deviceId) => DeviceRemoved?.Invoke(this, deviceId);
    void IMMNotificationClient.OnDefaultDeviceChanged(DataFlow flow, Role role, string defaultDeviceId) => DefaultDeviceChanged?.Invoke(this, new(flow, role, defaultDeviceId));
    void IMMNotificationClient.OnPropertyValueChanged(string pwstrDeviceId, PropertyKey key) => DevicePropertyChanged?.Invoke(this, new(pwstrDeviceId, key));

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed) return;
        if (disposing && _deviceEnumerator is not null)
        {
            if (_notificationCallbackRegistered)
            {
                _deviceEnumerator.UnregisterEndpointNotificationCallback(this);
            }
            _deviceEnumerator.Dispose();
        }
        _isDisposed = true;
    }
}
