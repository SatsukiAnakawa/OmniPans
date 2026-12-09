namespace OmniPans.Presentation.ViewModels;

// 単一オーディオデバイスのUI状態・操作を管理するViewModel
public partial class DeviceViewModel : ObservableObject, IDisposable,
    IRecipient<OsVolumeChangedMessage>,
    IRecipient<OsPanChangedMessage>
{
    private const int PostPanSyncDelayMs = 250;

    private readonly AudioEndpointController _audioEndpointController;
    private readonly UserDevicePreferencesService _userDevicePreferencesService;
    private readonly UserInteractionTracker _userInteractionTracker;
    private readonly IMessenger _messenger;
    private readonly ILogger<DeviceViewModel> _logger;
    private double _volumeBeforeMute;

    // OS通知のUI反映中に適用コマンドが再発火するのを防ぐフラグ
    private bool _isUpdatingFromOs;

    // アイコンクリックによるパンリセット操作中フラグ
    private bool _isTogglingPanReset;
    private bool _isDisposed;

    [ObservableProperty]
    private DisplayedDevice _device;

    [ObservableProperty]
    private double _volume;

    [ObservableProperty]
    private double _pan;

    public string Id => Device.Id;
    public string FriendlyName => Device.FriendlyName;
    public bool IsPanControlAvailable => Device.CanPan;

    public DeviceViewModel(
        DisplayedDevice device,
        AudioEndpointController audioEndpointController,
        UserDevicePreferencesService userDevicePreferencesService,
        UserInteractionTracker userInteractionTracker,
        IMessenger messenger,
        ILogger<DeviceViewModel> logger)
    {
        _device = device;
        _audioEndpointController = audioEndpointController;
        _userDevicePreferencesService = userDevicePreferencesService;
        _userInteractionTracker = userInteractionTracker;
        _messenger = messenger;
        _logger = logger;

        var settings = _userDevicePreferencesService.GetSyncedSettings(device.Id);
        _volume = settings.Volume;
        _pan = settings.Pan;

        _volumeBeforeMute = Math.Abs(_volume) > double.Epsilon ? _volume : DeviceSettings.DefaultVolume;

        _messenger.Register<OsVolumeChangedMessage>(this);
        _messenger.Register<OsPanChangedMessage>(this);
    }

    public void Receive(OsVolumeChangedMessage message)
    {
        if (_isDisposed || message.DeviceId != Id) return;
        SyncStateFromOS(message.NewVolume, Pan);
    }

    public void Receive(OsPanChangedMessage message)
    {
        if (_isDisposed || message.DeviceId != Id) return;
        SyncStateFromOS(Volume, message.NewPan);
    }

    [RelayCommand]
    private void HideDevice()
    {
        _messenger.Send(new HideDeviceRequestMessage(Id));
    }

    [RelayCommand]
    private void ToggleMute()
    {
        if (Math.Abs(Volume) > double.Epsilon)
        {
            Volume = 0;
        }
        else
        {
            Volume = _volumeBeforeMute;
        }
    }

    // パンの中央リセットと前回値復元のトグル
    [RelayCommand]
    private async Task TogglePanResetAsync()
    {
        if (_isTogglingPanReset) return;

        try
        {
            _isTogglingPanReset = true;
            var currentSettings = _userDevicePreferencesService.GetDeviceSettings(Id);
            bool shouldResetToCenter = Math.Abs(Pan) > double.Epsilon;
            double targetPan = shouldResetToCenter ? 0 : currentSettings.PanBeforeReset;

            if (!shouldResetToCenter && Math.Abs(targetPan) <= double.Epsilon)
            {
                return;
            }

            var updatedSettings = shouldResetToCenter
                ? currentSettings with { Pan = 0, PanBeforeReset = Pan }
                : currentSettings with { Pan = targetPan };

            _userDevicePreferencesService.UpdateDeviceSetting(Id, updatedSettings);
            _userInteractionTracker.RecordUserInteraction(Id);
            await _audioEndpointController.ApplyPanAsync(Id, targetPan, default);
            Pan = targetPan;
            await SyncActualDeviceStateAfterDelayAsync(default);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "デバイス '{DeviceName}' (ID: {DeviceId}) のパンのリセット操作中にエラーが発生しました。", FriendlyName, Id);
        }
        finally
        {
            _isTogglingPanReset = false;
        }
    }

    [RelayCommand]
    private async Task ApplyVolumeChangeAsync(CancellationToken cancellationToken)
    {
        var roundedVolume = (int)Math.Round(Volume);
        var currentSettings = _userDevicePreferencesService.GetDeviceSettings(Id);
        if (roundedVolume == (int)Math.Round(currentSettings.Volume)) return;

        _userInteractionTracker.RecordUserInteraction(Id);
        await _audioEndpointController.ApplyVolumeAsync(Id, roundedVolume, Pan, cancellationToken).ConfigureAwait(false);
        _userDevicePreferencesService.UpdateDeviceSetting(Id, currentSettings with { Volume = roundedVolume });
    }

    // パン変更の適用とOS側自動補正の事後同期
    [RelayCommand]
    private async Task ApplyPanChangeAsync(CancellationToken cancellationToken)
    {
        var roundedPan = (int)Math.Round(Pan);
        var currentSettings = _userDevicePreferencesService.GetDeviceSettings(Id);

        _userInteractionTracker.RecordUserInteraction(Id);
        await _audioEndpointController.ApplyPanAsync(Id, roundedPan, cancellationToken);
        _userDevicePreferencesService.UpdateDeviceSetting(Id, currentSettings with { Pan = roundedPan, PanBeforeReset = roundedPan });

        await SyncActualDeviceStateAfterDelayAsync(cancellationToken);
    }

    partial void OnVolumeChanged(double value)
    {
        if (Math.Abs(value) > double.Epsilon)
        {
            _volumeBeforeMute = value;
        }

        if (!_isUpdatingFromOs)
        {
            if (ApplyVolumeChangeCommand.IsRunning)
            {
                ApplyVolumeChangeCommand.Cancel();
            }
            ApplyVolumeChangeCommand.Execute(null);
        }
    }

    partial void OnPanChanged(double value)
    {
        if (_isTogglingPanReset) return;
        if (!_isUpdatingFromOs)
        {
            if (ApplyPanChangeCommand.IsRunning)
            {
                ApplyPanChangeCommand.Cancel();
            }
            ApplyPanChangeCommand.Execute(null);
        }
    }

    // パン適用後のOS側自動補正を遅延検出してUI・キャッシュへ反映
    private async Task SyncActualDeviceStateAfterDelayAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(PostPanSyncDelayMs, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (_isDisposed) return;

        double actualVolume = Math.Round(Device.GetMasterVolumeScalar() * 100.0);
        double actualPan = Device.GetPan() is double pan ? Math.Round(pan) : Pan;

        if (Math.Abs(actualVolume - Volume) >= 1.0 || (IsPanControlAvailable && Math.Abs(actualPan - Pan) >= 1.0))
        {
            SyncStateFromOS(actualVolume, actualPan);
        }
    }

    // OS状態をUIと設定キャッシュへ同期
    public void SyncStateFromOS(double osVolume, double osPan)
    {
        try
        {
            _isUpdatingFromOs = true;
            Volume = osVolume;

            if (IsPanControlAvailable)
            {
                Pan = osPan;
            }
        }
        finally
        {
            _isUpdatingFromOs = false;
        }

        // 次回操作時の変更判定ズレを防ぐため設定キャッシュも同期
        var currentSettings = _userDevicePreferencesService.GetDeviceSettings(Id);
        double syncedVolume = Math.Clamp(osVolume, DeviceSettings.MinVolume, DeviceSettings.MaxVolume);
        double syncedPan = IsPanControlAvailable
            ? Math.Clamp(osPan, DeviceSettings.MinPan, DeviceSettings.MaxPan)
            : currentSettings.Pan;

        if (Math.Abs(currentSettings.Volume - syncedVolume) >= 1.0 || Math.Abs(currentSettings.Pan - syncedPan) >= 1.0)
        {
            _userDevicePreferencesService.UpdateDeviceSetting(Id, currentSettings with
            {
                Volume = syncedVolume,
                Pan = syncedPan
            });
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
            if (ApplyVolumeChangeCommand.IsRunning) ApplyVolumeChangeCommand.Cancel();
            if (ApplyPanChangeCommand.IsRunning) ApplyPanChangeCommand.Cancel();
            _messenger.UnregisterAll(this);
        }
        _isDisposed = true;
    }
}
