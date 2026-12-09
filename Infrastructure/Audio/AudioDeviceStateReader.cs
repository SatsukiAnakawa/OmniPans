namespace OmniPans.Infrastructure.Audio;

// CoreAudio APIからデバイスの現在音量とパンを読み取るサービス
[SupportedOSPlatform("windows")]
public class AudioDeviceStateReader(
    CoreAudioDeviceService coreAudioDeviceService,
    ILogger<AudioDeviceStateReader> logger,
    DeviceFriendlyNameCache nameCache)
{
    // OS上の現在音量(0〜100)とパン(-100〜100)を取得
    public (double Volume, double Pan)? ReadCurrentState(string deviceId)
    {
        using var device = coreAudioDeviceService.GetDeviceById(deviceId);
        if (device is null)
        {
            logger.LogWarning("デバイスID {DeviceId} の状態読み取りに失敗しました。デバイスが見つかりません。", deviceId);
            return null;
        }

        string friendlyName = nameCache.GetFriendlyName(device);

        var endpointVolume = device.AudioEndpointVolume;
        if (endpointVolume is null)
        {
            logger.LogWarning("'{FriendlyName}' の AudioEndpointVolume が nullでした。", friendlyName);
            return (DeviceSettings.DefaultVolume, DeviceSettings.DefaultPan);
        }

        try
        {
            double osVolume = endpointVolume.MasterVolumeLevelScalar * 100.0;
            double osPan = DeviceSettings.DefaultPan;

            var channels = endpointVolume.Channels;
            if (channels?.Count >= 2)
            {
                osPan = PanCalculator.ConvertScalarsToPan(channels[0].VolumeLevelScalar, channels[1].VolumeLevelScalar);
            }

            return (Math.Round(osVolume), Math.Round(osPan));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "'{FriendlyName}' の現在のOS設定読み取り中にエラー発生。", friendlyName);
            return null;
        }
    }
}
