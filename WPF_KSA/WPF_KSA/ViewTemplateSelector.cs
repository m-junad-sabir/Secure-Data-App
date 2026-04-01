using System.Windows;
using System.Windows.Controls;
using WPF_KSA.Views;
using WPF_KSA.ViewModels;

namespace WPF_KSA;

public class ViewTemplateSelector : DataTemplateSelector
{
    public override DataTemplate SelectTemplate(object? item, DependencyObject container)
    {
        if (item is DashboardView || item is DashboardViewModel)
        {
            var template = new DataTemplate { DataType = typeof(DashboardView) };
            return template;
        }

        if (item is FileManagementView || item is FileManagementViewModel)
        {
            var template = new DataTemplate { DataType = typeof(FileManagementView) };
            return template;
        }

        if (item is UserManagementView || item is UserManagementViewModel)
        {
            var template = new DataTemplate { DataType = typeof(UserManagementView) };
            return template;
        }

        if (item is SettingsView || item is SettingsViewModel)
        {
            var template = new DataTemplate { DataType = typeof(SettingsView) };
            return template;
        }

        return base.SelectTemplate(item, container);
    }
}
