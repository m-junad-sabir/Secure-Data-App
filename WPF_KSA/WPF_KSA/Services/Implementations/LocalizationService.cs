using System.Globalization;
using System.Windows;

namespace WPF_KSA.Services.Implementations;

public class LocalizationService : ILocalizationService
{
    private string _currentLanguage = "en";
    private static LocalizationService? _instance;

    public string CurrentLanguage => _currentLanguage;

    public bool IsRTL => _currentLanguage == "ar";

    public static LocalizationService Instance => _instance ??= new LocalizationService();

    public string GetString(string key)
    {
        // For now, return the key as the value
        // In a real implementation, this would use .resx files
        return key;
    }

    public void SetLanguage(string languageCode)
    {
        _currentLanguage = languageCode;
        var flowDirection = languageCode == "ar" ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        
        if (Application.Current.MainWindow != null)
        {
            Application.Current.MainWindow.FlowDirection = flowDirection;
        }

        CultureInfo.CurrentCulture = new CultureInfo(languageCode);
        CultureInfo.CurrentUICulture = new CultureInfo(languageCode);
    }
}
