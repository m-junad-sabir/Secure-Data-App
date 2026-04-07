using System.Windows;

namespace SecureDataApp.Core
{
    public partial class App : Application
{
    public static void ChangeLanguage(string langCode)
{
    try 
    {
        // 1. Load the new file
        var dictUri = new Uri($"/Resources/StringResources.{langCode}.xaml", UriKind.Relative);
        ResourceDictionary newDict = new ResourceDictionary { Source = dictUri };

        // 2. Replace the old string dictionary in App Resources
        var mergedDicts = Application.Current.Resources.MergedDictionaries;
        for (int i = mergedDicts.Count - 1; i >= 0; i--)
        {
            if (mergedDicts[i].Source != null && mergedDicts[i].Source.OriginalString.Contains("StringResources"))
            {
                mergedDicts.RemoveAt(i);
            }
        }
        mergedDicts.Add(newDict);

        // 3. Update the Layout Direction for EVERY open window
        var direction = (langCode == "ar") ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        foreach (Window window in Application.Current.Windows)
        {
            window.FlowDirection = direction;
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error switching language: " + ex.Message);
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