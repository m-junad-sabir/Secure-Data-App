using System.Windows.Input;
using WPF_KSA.Services;
using WPF_KSA.Services.Implementations;

namespace WPF_KSA.ViewModels;

public class SettingsViewModel : ViewModelBase
{
    private readonly LocalizationService _localizationService;
    private string _currentLanguage = "en";
    private bool _autoLogout = true;
    private int _autoLogoutMinutes = 15;
    private ICommand? _changeLanguageCommand;

    public string CurrentLanguage
    {
        get => _currentLanguage;
        set => SetProperty(ref _currentLanguage, value);
    }

    public bool AutoLogout
    {
        get => _autoLogout;
        set => SetProperty(ref _autoLogout, value);
    }

    public int AutoLogoutMinutes
    {
        get => _autoLogoutMinutes;
        set => SetProperty(ref _autoLogoutMinutes, value);
    }

    public ICommand ChangeLanguageCommand => _changeLanguageCommand ??= new RelayCommand(ExecuteChangeLanguage);

    public SettingsViewModel(LocalizationService localizationService)
    {
        _localizationService = localizationService;
        CurrentLanguage = _localizationService.CurrentLanguage;
    }

    private void ExecuteChangeLanguage(object? parameter)
    {
        if (parameter is string language)
        {
            _localizationService.SetLanguage(language);
            CurrentLanguage = language;
        }
    }
}
