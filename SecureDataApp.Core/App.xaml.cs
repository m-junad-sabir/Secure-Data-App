using System.Windows;

namespace SecureDataApp.Core
{
    public partial class App : Application
{
    public static void ChangeLanguage(string langCode)
{
    var dictUri = new Uri($"/Resources/StringResources.{langCode}.xaml", UriKind.Relative);
    ResourceDictionary newDict = new ResourceDictionary { Source = dictUri };

    var mergedDicts = Application.Current.Resources.MergedDictionaries;
    
    // Remove old language dictionaries
    for (int i = mergedDicts.Count - 1; i >= 0; i--)
    {
        if (mergedDicts[i].Source != null && mergedDicts[i].Source.OriginalString.Contains("StringResources"))
        {
            mergedDicts.RemoveAt(i);
        }
    }
    
    mergedDicts.Add(newDict);

    // Flip direction for all open windows
    var direction = (langCode == "ar") ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
    foreach (Window window in Application.Current.Windows)
    {
        window.FlowDirection = direction;
    }
}

    private void SetEnglish_Click(object sender, RoutedEventArgs e)
    {
        App.ChangeLanguage("en");
    }

    private void SetArabic_Click(object sender, RoutedEventArgs e)
    {
        App.ChangeLanguage("ar");
    }
}
}