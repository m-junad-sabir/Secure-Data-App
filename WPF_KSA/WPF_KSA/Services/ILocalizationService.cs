namespace WPF_KSA.Services;

public interface ILocalizationService
{
    string GetString(string key);
    void SetLanguage(string languageCode);
    string CurrentLanguage { get; }
    bool IsRTL { get; }
}
