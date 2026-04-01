using System.Windows;
using WPF_KSA.ViewModels;

namespace WPF_KSA.Views;

public partial class VaultSelectionView : System.Windows.Controls.UserControl
{
    public VaultSelectionView()
    {
        InitializeComponent();
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is VaultSelectionViewModel vm)
        {
            vm.VaultPassword = PasswordBox.Password;
        }
    }
}
