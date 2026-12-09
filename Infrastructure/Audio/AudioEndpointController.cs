namespace OmniPans.Infrastructure.Audio;

// 表示中デバイスの音量およびパンをCoreAudioへ適用するコントローラ
public class AudioEndpointController(
    ILogger<AudioEndpointController> logger,
    AudioDeviceMonitor audioDeviceMonitor)
{
    // 指定デバイスの音量とパンを適用（モノラル時は音量のみ）
    public Task ApplyVolumeAsync(string deviceId, double targetUIVolume, double targetPan, CancellationToken cancellationToken = default)
    {
        var device = audioDeviceMonitor.GetDeviceById(deviceId);
        if (device is null) return Task.CompletedTask;

        float masterVolumeScalar = Math.Clamp((float)targetUIVolume / 100.0f, 0.0f, 1.0f);
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (device.CanPan)
            {
                var (leftPanScalar, rightPanScalar) = PanCalculator.ConvertPanToScalars((float)targetPan);
                float finalLeftScalar = masterVolumeScalar * leftPanScalar;
                float finalRightScalar = masterVolumeScalar * rightPanScalar;
                device.SetStereoVolumeScalars(finalLeftScalar, finalRightScalar);
            }
            else
            {
                device.SetMonoVolumeScalar(masterVolumeScalar);
            }
        }
        catch (OperationCanceledException ex)
        {
            logger.LogDebug(ex, "'{DeviceName}' への音量適用タスクはキャンセルされました。", device.FriendlyName);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "'{DeviceName}' の音量適用(パン考慮)中にエラー発生。", device.FriendlyName);
        }
        return Task.CompletedTask;
    }

    // 現在の音量を維持したままパンのみを適用
    public Task ApplyPanAsync(string deviceId, double targetPan, CancellationToken cancellationToken = default)
    {
        var device = audioDeviceMonitor.GetDeviceById(deviceId);
        if (device is null || !device.CanPan) return Task.CompletedTask;

        double currentVolume = device.GetMasterVolumeScalar() * 100.0;
        return ApplyVolumeAsync(deviceId, currentVolume, targetPan, cancellationToken);
    }
}
