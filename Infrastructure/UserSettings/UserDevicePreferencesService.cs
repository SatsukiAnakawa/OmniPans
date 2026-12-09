using System.Collections.Concurrent;

namespace OmniPans.Infrastructure.UserSettings;

// ユーザーごとのデバイス設定と表示状態の管理・永続化サービス
public class UserDevicePreferencesService : IDisposable
{
    private readonly ConcurrentDictionary<string, DeviceSettings> _deviceSettingsCache;
    private readonly DeviceSettingsManager _settingsManager;
    private readonly ILogger<UserDevicePreferencesService> _logger;
    private readonly AudioDeviceStateReader _audioDeviceStateReader;
    private readonly Subject<bool> _saveTrigger = new();
    private readonly IDisposable _saveSubscription;
    private bool _isDisposed;

    internal UserDevicePreferencesService(
       DeviceSettingsManager settingsManager,
       ILogger<UserDevicePreferencesService> logger,
       AudioDeviceStateReader audioDeviceStateReader,
       BehaviorConfig config,
       Dictionary<string, DeviceSettings> initialSettings)
    {
        _settingsManager = settingsManager;
        _logger = logger;
        _audioDeviceStateReader = audioDeviceStateReader;

        _deviceSettingsCache = new ConcurrentDictionary<string, DeviceSettings>(initialSettings);
        // 変更通知をスロットリングして直列で自動保存を実行
        _saveSubscription = _saveTrigger
            .Throttle(TimeSpan.FromSeconds(config.AutoSaveDelaySeconds))
            .Select(_ => Observable.FromAsync(SaveAllSettingsSafelyAsync))
            .Concat()
            .Subscribe();
    }

    // OSの現在状態とキャッシュを同期して最新設定を取得
    public DeviceSettings GetSyncedSettings(string deviceId)
    {
        var currentState = _audioDeviceStateReader.ReadCurrentState(deviceId);
        if (currentState.HasValue)
        {
            // 未登録時は新規作成、登録済み時は IsUserHidden を維持して音量・パンを更新
            return _deviceSettingsCache.AddOrUpdate(deviceId,
                CreateDefaultSettings,
                (id, savedSetting) => savedSetting with
                {
                    Volume = Math.Clamp(currentState.Value.Volume, DeviceSettings.MinVolume, DeviceSettings.MaxVolume),
                    Pan = Math.Clamp(currentState.Value.Pan, DeviceSettings.MinPan, DeviceSettings.MaxPan)
                });
        }

        // OS状態を取得できない場合はキャッシュ値または初期値にフォールバック
        return GetDeviceSettings(deviceId);
    }

    // キャッシュから設定を取得（未登録時は初期設定を生成）
    public DeviceSettings GetDeviceSettings(string deviceId)
    {
        ArgumentException.ThrowIfNullOrEmpty(deviceId);
        return _deviceSettingsCache.GetOrAdd(deviceId, CreateDefaultSettings);
    }

    // OSの現在音量とパンからデバイス初期設定を生成
    private DeviceSettings CreateDefaultSettings(string deviceId)
    {
        var currentState = _audioDeviceStateReader.ReadCurrentState(deviceId);
        double currentVolume = currentState?.Volume ?? DeviceSettings.DefaultVolume;
        double currentPan = currentState?.Pan ?? DeviceSettings.DefaultPan;

        return new DeviceSettings
        {
            Volume = Math.Clamp(currentVolume, DeviceSettings.MinVolume, DeviceSettings.MaxVolume),
            Pan = Math.Clamp(currentPan, DeviceSettings.MinPan, DeviceSettings.MaxPan),
            IsUserHidden = false
        };
    }

    // キャッシュを更新し自動保存をトリガー
    public void UpdateDeviceSetting(string deviceId, DeviceSettings newSettings)
    {
        ArgumentException.ThrowIfNullOrEmpty(deviceId);
        ArgumentNullException.ThrowIfNull(newSettings);

        _deviceSettingsCache[deviceId] = newSettings;
        _saveTrigger.OnNext(true);
    }

    // デバイスの非表示設定を更新
    public void SetUserHiddenPreference(string deviceId, bool isHidden)
    {
        ArgumentException.ThrowIfNullOrEmpty(deviceId);
        var currentSettings = GetDeviceSettings(deviceId);
        if (currentSettings.IsUserHidden == isHidden) return;

        var newSettings = currentSettings with { IsUserHidden = isHidden };
        UpdateDeviceSetting(deviceId, newSettings);
    }

    public List<string> GetHiddenDeviceIds()
    {
        return _deviceSettingsCache
            .Where(pair => pair.Value.IsUserHidden)
            .Select(pair => pair.Key)
            .ToList();
    }

    // 自動保存中の未処理例外でストリームが停止しないよう安全に保存
    private async Task SaveAllSettingsSafelyAsync()
    {
        try
        {
            await SaveAllSettingsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ユーザー設定の自動保存中に予期せぬエラーが発生しました。");
        }
    }

    // 全設定のスナップショットを非同期保存
    public Task SaveAllSettingsAsync()
    {
        _logger.LogInformation("ユーザー設定をファイルに保存しています...");
        var settingsToSave = new Dictionary<string, DeviceSettings>(_deviceSettingsCache);
        return _settingsManager.SaveSettingsAsync(settingsToSave);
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
            _saveSubscription?.Dispose();
            _saveTrigger?.Dispose();
        }
        _isDisposed = true;
    }
}
