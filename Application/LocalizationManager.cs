namespace OmniPans.Application;

// UI言語リソースの切り替えと保存管理
public static class LocalizationManager
{
    public const string Japanese = "ja";
    public const string English = "en";

    private const string StringsDictionaryMarker = "Themes/Strings.";
    private static readonly System.Text.UTF8Encoding Utf8WithoutBom = new(encoderShouldEmitUTF8Identifier: false);

    public static string CurrentLanguage { get; private set; } = Japanese;

    // 保存済み設定またはOS表示言語から初期言語を読み込んで適用
    public static void Initialize()
    {
        var savedLanguage = TryLoadSavedLanguage();
        var initialLanguage = savedLanguage ?? (CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals(Japanese, StringComparison.OrdinalIgnoreCase)
            ? Japanese
            : English);

        ApplyLanguage(initialLanguage, save: false);
    }

    // 指定言語へ切り替えて設定ファイルに保存
    public static void SetLanguage(string? languageCode)
    {
        var normalized = NormalizeLanguage(languageCode);
        ApplyLanguage(normalized, save: true);
    }

    // リソース辞書からローカライズ文字列を取得
    public static string GetString(string key)
    {
        if (string.IsNullOrEmpty(key)) return string.Empty;
        return System.Windows.Application.Current?.TryFindResource(key) as string ?? key;
    }

    // リソース辞書から取得した書式文字列を整形
    public static string Format(string key, params object[] args)
    {
        var format = GetString(key);
        return string.Format(CultureInfo.CurrentCulture, format, args);
    }

    // 言語辞書をAppリソースへ反映し必要に応じて設定を永続化
    private static void ApplyLanguage(string languageCode, bool save)
    {
        CurrentLanguage = languageCode;

        var app = System.Windows.Application.Current;
        if (app is not null)
        {
            var mergedDictionaries = app.Resources.MergedDictionaries;
            var newDictionary = new ResourceDictionary
            {
                Source = new Uri($"/Themes/Strings.{languageCode}.xaml", UriKind.Relative)
            };

            int existingIndex = -1;
            for (int i = 0; i < mergedDictionaries.Count; i++)
            {
                var sourceText = mergedDictionaries[i].Source?.OriginalString;
                if (sourceText is not null && sourceText.Contains(StringsDictionaryMarker, StringComparison.OrdinalIgnoreCase))
                {
                    existingIndex = i;
                    break;
                }
            }

            if (existingIndex >= 0)
            {
                mergedDictionaries[existingIndex] = newDictionary;
            }
            else
            {
                mergedDictionaries.Add(newDictionary);
            }
        }

        if (save)
        {
            SaveLanguage(languageCode);
        }
    }

    // 言語コードをサポート対象（ja / en）へ正規化
    private static string NormalizeLanguage(string? languageCode)
    {
        return string.Equals(languageCode?.Trim(), English, StringComparison.OrdinalIgnoreCase)
            ? English
            : Japanese;
    }

    // 保存済み言語設定を読み込み（未設定・不正値時はnull）
    private static string? TryLoadSavedLanguage()
    {
        try
        {
            var settingsPath = GetLanguageSettingsPath();
            if (!File.Exists(settingsPath)) return null;

            var content = File.ReadAllText(settingsPath, Utf8WithoutBom).Trim();
            if (string.Equals(content, Japanese, StringComparison.OrdinalIgnoreCase)) return Japanese;
            if (string.Equals(content, English, StringComparison.OrdinalIgnoreCase)) return English;
            return null;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "言語設定の読み込みに失敗しました。");
            return null;
        }
    }

    // 選択された言語コードをAppDataへ保存
    private static void SaveLanguage(string languageCode)
    {
        try
        {
            var settingsPath = GetLanguageSettingsPath();
            var directory = Path.GetDirectoryName(settingsPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(settingsPath, languageCode, Utf8WithoutBom);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "言語設定の保存に失敗しました。");
        }
    }

    private static string GetLanguageSettingsPath()
    {
        return Path.Combine(AppConstants.AppDataDirectory, AppConstants.LanguageSettingsFileName);
    }
}
