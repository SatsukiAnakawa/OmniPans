namespace OmniPans.Infrastructure.Audio;

// OSからの音量・パン変更通知デリゲート
public delegate void OsVolumeNotificationDelegate(float newVolumeScalar, double? newPan);

// MMDeviceをラップしUI表示用のデバイス情報と音量・パン操作を提供
public class DisplayedDevice : IDisposable
{
    private const float SilentVolumeThreshold = 0.00001f;

    private readonly MMDevice _mmDevice;
    private readonly ILogger<DisplayedDevice> _logger;
    private OsNotificationHandler? _attachedHandler;
    private bool _isDisposed;

    public event OsVolumeNotificationDelegate? OsVolumeNotificationReceived;
    public string Id => _mmDevice.ID;
    public string FriendlyName { get; }
    public bool CanPan => _mmDevice.AudioEndpointVolume?.Channels.Count >= 2;

    public DisplayedDevice(MMDevice mmDevice, string friendlyName, ILogger<DisplayedDevice> logger)
    {
        ArgumentNullException.ThrowIfNull(mmDevice);
        ArgumentNullException.ThrowIfNull(logger);

        _mmDevice = mmDevice;
        _logger = logger;
        FriendlyName = friendlyName;
        try
        {
            if (_mmDevice.AudioEndpointVolume is not null)
            {
                _mmDevice.AudioEndpointVolume.OnVolumeNotification += OnNaudioVolumeNotification;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "デバイス {DeviceId} のイベント購読中にエラーが発生しました。", mmDevice.ID);
        }
    }

    internal void AttachNotificationHandler(OsNotificationHandler handler)
    {
        _attachedHandler = handler;
    }

    public float GetMasterVolumeScalar()
    {
        try
        {
            return _mmDevice.AudioEndpointVolume?.MasterVolumeLevelScalar ?? 0.0f;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "デバイス {DeviceId} のマスター音量取得に失敗しました。", Id);
            return 0.0f;
        }
    }

    // 現在のパン値(-100〜100)を取得（ミュート・無音・非ステレオ時はnull）
    public double? GetPan()
    {
        try
        {
            var endpointVolume = _mmDevice.AudioEndpointVolume;
            if (endpointVolume is null || endpointVolume.Mute || endpointVolume.MasterVolumeLevelScalar <= SilentVolumeThreshold)
            {
                return null;
            }

            var channels = endpointVolume.Channels;
            if (channels is not { Count: >= 2 })
            {
                return null;
            }

            return PanCalculator.ConvertScalarsToPan(channels[0].VolumeLevelScalar, channels[1].VolumeLevelScalar);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "デバイス {DeviceId} のパン値取得に失敗しました。", Id);
            return null;
        }
    }

    public void SetStereoVolumeScalars(float leftScalar, float rightScalar)
    {
        var channels = _mmDevice.AudioEndpointVolume?.Channels;
        if (channels is not { Count: >= 2 }) return;
        try
        {
            channels[0].VolumeLevelScalar = leftScalar;
            channels[1].VolumeLevelScalar = rightScalar;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "デバイス {DeviceId} のステレオ音量設定に失敗しました。", Id);
        }
    }

    public void SetMonoVolumeScalar(float masterScalar)
    {
        var channels = _mmDevice.AudioEndpointVolume?.Channels;
        if (channels is not { Count: 1 }) return;

        try
        {
            channels[0].VolumeLevelScalar = masterScalar;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "デバイス {DeviceId} のモノラル音量設定に失敗しました。", Id);
        }
    }

    private void OnNaudioVolumeNotification(AudioVolumeNotificationData data)
    {
        var newPan = CalculatePanFromNotification(data);
        OsVolumeNotificationReceived?.Invoke(data.MasterVolume, newPan);
    }

    // 通知データからパン値を算出（ミュート・無音・非ステレオ時はnull）
    private static double? CalculatePanFromNotification(AudioVolumeNotificationData data)
    {
        if (data.Muted || data.MasterVolume <= SilentVolumeThreshold)
        {
            return null;
        }

        if (data.ChannelVolume is not { Length: >= 2 } channelVolumes)
        {
            return null;
        }

        return PanCalculator.ConvertScalarsToPan(channelVolumes[0], channelVolumes[1]);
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
            if (_mmDevice.AudioEndpointVolume is not null)
            {
                _mmDevice.AudioEndpointVolume.OnVolumeNotification -= OnNaudioVolumeNotification;
            }

            if (_attachedHandler is not null)
            {
                this.OsVolumeNotificationReceived -= _attachedHandler.HandleOsVolumeNotification;
                _attachedHandler.Dispose();
                _attachedHandler = null;
            }

            // 所有権を持つ内部MMDeviceを破棄
            _mmDevice.Dispose();
        }
        _isDisposed = true;
    }
}
