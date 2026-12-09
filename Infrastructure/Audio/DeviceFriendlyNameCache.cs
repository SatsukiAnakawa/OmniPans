using System.Collections.Concurrent;

namespace OmniPans.Infrastructure.Audio;

// デバイスのフレンドリー名をメモリ内にキャッシュするサービス
[SupportedOSPlatform("windows")]
public class DeviceFriendlyNameCache(
    CoreAudioDeviceService coreAudioDeviceService,
    ILogger<DeviceFriendlyNameCache> logger)
{
    private readonly ConcurrentDictionary<string, string> _nameCache = new();

    public string GetFriendlyName(MMDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        if (_nameCache.TryGetValue(device.ID, out var cachedName))
        {
            return cachedName;
        }

        try
        {
            var friendlyName = device.FriendlyName;
            _nameCache[device.ID] = friendlyName;
            return friendlyName;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "デバイスID {DeviceId} のFriendlyName取得に失敗しました。", device.ID);
            var fallbackName = CreateUnknownDeviceName(device.ID);
            _nameCache[device.ID] = fallbackName;
            return fallbackName;
        }
    }

    public string GetFriendlyName(string deviceId)
    {
        ArgumentException.ThrowIfNullOrEmpty(deviceId);
        if (_nameCache.TryGetValue(deviceId, out var cachedName))
        {
            return cachedName;
        }

        using var device = coreAudioDeviceService.GetDeviceById(deviceId);
        if (device is null)
        {
            logger.LogWarning("デバイスID {DeviceId} の名前取得に失敗しました。デバイスが見つかりません。", deviceId);
            var fallbackName = CreateUnknownDeviceName(deviceId);
            _nameCache[deviceId] = fallbackName;
            return fallbackName;
        }

        return GetFriendlyName(device);
    }

    public void Invalidate(string deviceId)
    {
        _nameCache.TryRemove(deviceId, out _);
    }

    private static string CreateUnknownDeviceName(string deviceId)
    {
        return LocalizationManager.Format("String.Device.UnknownFormat", deviceId[..Math.Min(4, deviceId.Length)]);
    }
}
