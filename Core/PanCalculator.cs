namespace OmniPans.Core;

// パン値（-100〜100）と左右チャンネル音量スカラー（0.0〜1.0）の相互変換
public static class PanCalculator
{
    private const float ScalarComparisonTolerance = 0.00001f;

    // パン値を左右チャンネル音量スカラーへ変換
    public static (float LeftScalar, float RightScalar) ConvertPanToScalars(float panValue)
    {
        panValue = Math.Clamp(panValue, -100f, 100f);
        float leftScalar = panValue <= 0f ? 1.0f : (100.0f - panValue) / 100.0f;
        float rightScalar = panValue <= 0f ? (panValue + 100.0f) / 100.0f : 1.0f;
        return (leftScalar, rightScalar);
    }

    // 左右チャンネル音量スカラーをパン値へ変換
    public static double ConvertScalarsToPan(float leftScalar, float rightScalar)
    {
        static bool IsScalarEffectivelyZero(float scalar) => Math.Abs(scalar) < ScalarComparisonTolerance;
        return (IsScalarEffectivelyZero(leftScalar), IsScalarEffectivelyZero(rightScalar)) switch
        {
            (true, true) => 0.0,
            (true, false) => 100.0,
            (false, true) => -100.0,
            _ => CalculateDetailedPan(leftScalar, rightScalar)
        };
    }

    // 左右スカラー比からの詳細パン計算
    private static double CalculateDetailedPan(float leftScalar, float rightScalar)
    {
        double panValue = leftScalar >= rightScalar
            ? -100.0 * (1.0 - (double)rightScalar / leftScalar)
            : 100.0 * (1.0 - (double)leftScalar / rightScalar);
        return Math.Clamp(panValue, -100.0, 100.0);
    }
}
