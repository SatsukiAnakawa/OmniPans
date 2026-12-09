namespace OmniPans.Infrastructure.Audio;

// オーディオデバイスの接続状態を監視し表示用リストを管理
[SupportedOSPlatform("windows")]
public class AudioDeviceMonitor : IDisposable
{
    private readonly ILogger<AudioDeviceMonitor> _logger;
    private readonly ILoggerFactory _loggerFactory;
    private readonly CoreAudioDeviceService _coreAudioDeviceService;
    private readonly WpfDispatcherService _dispatcherService;
    private readonly DeviceFilter _deviceFilter;
    private readonly Func<string, OsNotificationHandler> _createNotificationHandler;
    private readonly DeviceFriendlyNameCache _nameCache;
    private readonly PanChangeNotifier _panChangeNotifier;
    private readonly ObservableCollection<DisplayedDevice> _managedDevices = [];
    private bool _isDisposed;

    public ReadOnlyObservableCollection<DisplayedDevice> DisplayDevices { get; }

    public AudioDeviceMonitor(
        ILogger<AudioDeviceMonitor> logger,
        ILoggerFactory loggerFactory,
        CoreAudioDeviceService coreAudioDeviceService,
        WpfDispatcherService dispatcherService,
        DeviceFilter deviceFilter,
        Func<string, OsNotificationHandler> createNotificationHandler,
        DeviceFriendlyNameCache nameCache,
        PanChangeNotifier panChangeNotifier)
    {
        _logger = logger;
        _loggerFactory = loggerFactory;
        _coreAudioDeviceService = coreAudioDeviceService;
        _dispatcherService = dispatcherService;
        _deviceFilter = deviceFilter;
        _createNotificationHandler = createNotificationHandler;
        _nameCache = nameCache;
        _panChangeNotifier = panChangeNotifier;
        DisplayDevices = new ReadOnlyObservableCollection<DisplayedDevice>(_managedDevices);

        _coreAudioDeviceService.DeviceAdded += OnCoreDeviceAdded;
        _coreAudioDeviceService.DeviceRemoved += OnCoreDeviceRemoved;
        _coreAudioDeviceService.DeviceStateChanged += OnCoreDeviceStateChanged;
        _coreAudioDeviceService.DefaultDeviceChanged += OnCoreDefaultDeviceChanged;

        _dispatcherService.BeginInvoke(RefreshDeviceListInternal);
    }

    public void RefreshDeviceList() => _dispatcherService.BeginInvoke(RefreshDeviceListInternal);
    public DisplayedDevice? GetDeviceById(string deviceId) => _managedDevices.FirstOrDefault(d => d.Id == deviceId);
    public string? GetDeviceFriendlyNameById(string deviceId) => GetDeviceById(deviceId)?.FriendlyName;

    // システムのアクティブデバイスと管理下リストを同期
    private void RefreshDeviceListInternal()
    {
        try
        {
            _logger.LogDebug("デバイスリストの更新処理を開始...");
            var currentSystemDevices = TryGetActiveRenderDevices();
            if (currentSystemDevices is null) return;

            var displayableDevices = _deviceFilter.GetDisplayableDevices(currentSystemDevices).ToList();
            var displayableDeviceIds = displayableDevices.Select(d => d.ID).ToHashSet();
            var managedDeviceIds = _managedDevices.Select(d => d.Id).ToHashSet();

            var deviceIdsToRemove = managedDeviceIds.Except(displayableDeviceIds).ToList();
            foreach (var deviceId in deviceIdsToRemove)
            {
                RemoveDeviceInternal(deviceId);
            }

            foreach (var device in displayableDevices)
            {
                if (!managedDeviceIds.Contains(device.ID))
                {
                    AddDeviceInternal(device);
                }
                else
                {
                    device.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "デバイスリストの更新処理中に予期せぬエラーが発生しました。");
        }
    }

    // アクティブな音声出力デバイスを取得（失敗時はnull）
    private List<MMDevice>? TryGetActiveRenderDevices()
    {
        try
        {
            return _coreAudioDeviceService.GetActiveRenderDevices().ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "アクティブなレンダリングデバイスの取得中にエラーが発生しました。");
            return null;
        }
    }

    // デバイスIDから新規デバイスを取得し表示対象なら追加
    private void AddDeviceInternal(string deviceId)
    {
        if (string.IsNullOrEmpty(deviceId) || _managedDevices.Any(d => d.Id == deviceId)) return;

        var mmDevice = _coreAudioDeviceService.GetDeviceById(deviceId);
        if (mmDevice is null) return;

        if (_deviceFilter.GetDisplayableDevices([mmDevice]).Any())
        {
            AddDeviceInternal(mmDevice);
            return;
        }

        mmDevice.Dispose();
    }

    // MMDeviceをラップして管理下リストへ追加
    private void AddDeviceInternal(MMDevice device)
    {
        var displayDevice = CreateManagedDevice(device);
        _managedDevices.Add(displayDevice);
        _logger.LogInformation("デバイス '{FriendlyName}' をリストに追加しました。", displayDevice.FriendlyName);
    }

    // MMDeviceからロガーと通知ハンドラを紐付けたDisplayedDeviceを生成
    private DisplayedDevice CreateManagedDevice(MMDevice rawDevice)
    {
        var friendlyName = _nameCache.GetFriendlyName(rawDevice);
        var displayDevice = new DisplayedDevice(rawDevice, friendlyName, _loggerFactory.CreateLogger<DisplayedDevice>());

        var handler = _createNotificationHandler(displayDevice.Id);
        displayDevice.OsVolumeNotificationReceived += handler.HandleOsVolumeNotification;
        displayDevice.AttachNotificationHandler(handler);

        return displayDevice;
    }

    // 指定デバイスをキャッシュと管理下リストから削除して破棄
    private void RemoveDeviceInternal(string deviceId)
    {
        if (string.IsNullOrEmpty(deviceId)) return;

        var deviceToRemove = _managedDevices.FirstOrDefault(d => d.Id == deviceId);
        if (deviceToRemove is null) return;

        _nameCache.Invalidate(deviceId);
        _logger.LogInformation("デバイス '{FriendlyName}' をリストから削除します。", deviceToRemove.FriendlyName);

        _managedDevices.Remove(deviceToRemove);
        deviceToRemove.Dispose();
    }

    // すべての管理下デバイスを安全に削除・破棄
    private void ClearAllManagedDevices()
    {
        var deviceIds = _managedDevices.Select(d => d.Id).ToList();
        foreach (var deviceId in deviceIds)
        {
            RemoveDeviceInternal(deviceId);
        }

        if (_managedDevices.Any())
        {
            _logger.LogWarning("ClearAllManagedDevices後も管理下のデバイスが残っています。");
            _managedDevices.Clear();
        }
    }

    private void OnCoreDeviceAdded(object? sender, string deviceId) => _dispatcherService.BeginInvoke(() => AddDeviceInternal(deviceId));
    private void OnCoreDeviceRemoved(object? sender, string deviceId) => _dispatcherService.BeginInvoke(() => RemoveDeviceInternal(deviceId));
    private void OnCoreDeviceStateChanged(object? sender, DeviceStateChangedArgs args) => _dispatcherService.BeginInvoke(RefreshDeviceListInternal);
    private void OnCoreDefaultDeviceChanged(object? sender, DefaultDeviceChangedArgs args) => _dispatcherService.BeginInvoke(RefreshDeviceListInternal);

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
            if (_coreAudioDeviceService is not null)
            {
                _coreAudioDeviceService.DeviceAdded -= OnCoreDeviceAdded;
                _coreAudioDeviceService.DeviceRemoved -= OnCoreDeviceRemoved;
                _coreAudioDeviceService.DeviceStateChanged -= OnCoreDeviceStateChanged;
                _coreAudioDeviceService.DefaultDeviceChanged -= OnCoreDefaultDeviceChanged;
            }
            _dispatcherService.Invoke(ClearAllManagedDevices);
            _panChangeNotifier?.Dispose();
        }

        _isDisposed = true;
    }
}
