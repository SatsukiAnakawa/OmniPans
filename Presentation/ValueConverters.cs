using OmniPans.Presentation.Constants;
using System.Windows.Data;

namespace OmniPans.Presentation.Converters;

// 非ゼロ値の場合にVisibleを返すコンバータ
public class DoubleGreaterThanZeroToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double d)
        {
            return Math.Abs(d) > double.Epsilon ? Visibility.Visible : Visibility.Collapsed;
        }
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

// パン値と方向に応じたアイコン不透明度コンバータ
public class PanToOpacityConverter : IMultiValueConverter
{
    private const double MinOpacity = 0.3;
    private const double MaxOpacity = 1.0;

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2 || values[0] is not double pan || values[1] is not string direction)
        {
            return MaxOpacity;
        }

        if (pan < 0)
        {
            return direction == "Left"
                ? MaxOpacity
                : MinOpacity + (MaxOpacity - MinOpacity) * (pan + 100.0) / 100.0;
        }

        return direction == "Right"
            ? MaxOpacity
            : MinOpacity + (MaxOpacity - MinOpacity) * (100.0 - pan) / 100.0;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

// 音量値をアイコンGlyph文字列へ変換するコンバータ
public class VolumeToIconGlyphConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not double volume)
        {
            return IconGlyphs.VolumeLevel3;
        }

        if (Math.Abs(volume) < double.Epsilon) return IconGlyphs.VolumeMute;
        if (volume < AppConstants.VolumeThresholdLow) return IconGlyphs.VolumeLevel1;
        if (volume < AppConstants.VolumeThresholdMid) return IconGlyphs.VolumeLevel2;
        return IconGlyphs.VolumeLevel3;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

