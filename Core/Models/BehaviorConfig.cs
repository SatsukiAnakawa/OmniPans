namespace OmniPans.Core.Models;

// アプリケーションの動作タイミング設定
public record BehaviorConfig
{
    // OS音量変更通知のデバウンス時間（ミリ秒）
    public int OsVolumeNotificationDebounceMs { get; init; } = 300;

    // ユーザー操作によるOS通知無視の猶予期間（ミリ秒）
    public int UserInteractionGracePeriodMs { get; init; } = 200;

    // OSパン変更通知のデバウンス時間（ミリ秒）
    public int OsPanNotificationDebounceMs { get; init; } = 400;

    // ユーザー設定自動保存の遅延時間（秒）
    public int AutoSaveDelaySeconds { get; init; } = 3;
}
