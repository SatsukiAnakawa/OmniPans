namespace OmniPans.Presentation.Controls;

// スライダー視覚計算の入力情報
public record SliderMetrics(
    double TrackActualWidth,
    double ThumbActualWidth,
    double Value,
    double Minimum,
    double Maximum
);

// スライダー視覚計算の出力結果
public record SliderVisuals(
    double TrackValueWidth,
    Thickness TrackValueMargin,
    HorizontalAlignment TrackValueHorizontalAlignment,
    double ThumbLeftMargin
);

// スライダーの視覚プロパティ計算インターフェース
public interface ISliderVisualsCalculator
{
    SliderVisuals Calculate(SliderMetrics metrics);
}

// 通常スライダー（左端基準）の視覚計算
public class NormalSliderCalculator : ISliderVisualsCalculator
{
    public SliderVisuals Calculate(SliderMetrics metrics)
    {
        double range = metrics.Maximum - metrics.Minimum;
        double percentage = (range > double.Epsilon) ? (metrics.Value - metrics.Minimum) / range : 0;
        double trackValueWidth = Math.Clamp(percentage * metrics.TrackActualWidth, 0, metrics.TrackActualWidth);
        double thumbTargetCenterPosition = Math.Clamp(percentage, 0.0, 1.0) * metrics.TrackActualWidth;
        double thumbLeftMargin = thumbTargetCenterPosition - (metrics.ThumbActualWidth / 2.0);
        thumbLeftMargin = Math.Clamp(thumbLeftMargin, 0, metrics.TrackActualWidth - metrics.ThumbActualWidth);

        return new SliderVisuals(
            trackValueWidth,
            new Thickness(0),
            HorizontalAlignment.Left,
            thumbLeftMargin
        );
    }
}

// パン（左右バランス）用スライダーの視覚計算
public class PanSliderCalculator : ISliderVisualsCalculator
{
    public SliderVisuals Calculate(SliderMetrics metrics)
    {
        double trackHalfWidth = metrics.TrackActualWidth / 2.0;
        double trackValueWidth;
        Thickness trackValueMargin;
        HorizontalAlignment trackValueAlignment;

        // 中央を起点に左右方向へトラック幅を計算
        if (metrics.Value.CompareTo(0.0) >= 0)
        {
            trackValueAlignment = HorizontalAlignment.Left;
            trackValueMargin = new Thickness(trackHalfWidth, 0, 0, 0);
            double valueRatio = (metrics.Maximum.CompareTo(0.0) == 0) ? 0 : metrics.Value / metrics.Maximum;
            trackValueWidth = Math.Clamp(valueRatio * trackHalfWidth, 0, trackHalfWidth);
        }
        else
        {
            trackValueAlignment = HorizontalAlignment.Right;
            trackValueMargin = new Thickness(0, 0, trackHalfWidth, 0);
            double valueRatio = (metrics.Minimum.CompareTo(0.0) == 0) ? 0 : metrics.Value / metrics.Minimum;
            trackValueWidth = Math.Clamp(valueRatio * trackHalfWidth, 0, trackHalfWidth);
        }

        // Thumb中心位置から左マージンを計算しトラック範囲内へクランプ
        double range = metrics.Maximum - metrics.Minimum;
        double percentage = (range > double.Epsilon) ? (metrics.Value - metrics.Minimum) / range : 0;
        double thumbTargetCenterPosition = Math.Clamp(percentage, 0.0, 1.0) * metrics.TrackActualWidth;
        double thumbLeftMargin = thumbTargetCenterPosition - (metrics.ThumbActualWidth / 2.0);
        thumbLeftMargin = Math.Clamp(thumbLeftMargin, 0, metrics.TrackActualWidth - metrics.ThumbActualWidth);

        return new SliderVisuals(
            trackValueWidth,
            trackValueMargin,
            trackValueAlignment,
            thumbLeftMargin
        );
    }
}

