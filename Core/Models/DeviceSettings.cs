namespace OmniPans.Core.Models;

// デバイスごとの不変設定モデル
public record DeviceSettings
{
    public const double DefaultVolume = 100.0;
    public const double MinVolume = 0.0;
    public const double MaxVolume = 100.0;
    public const double DefaultPan = 0.0;
    public const double MinPan = -100.0;
    public const double MaxPan = 100.0;

    public double Volume { get; init; } = DefaultVolume;
    public double Pan { get; init; } = DefaultPan;
    public bool IsUserHidden { get; init; } = false;

    // パンリセット直前の保持値
    public double PanBeforeReset { get; init; } = DefaultPan;
}
