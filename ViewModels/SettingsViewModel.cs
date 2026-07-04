using System.Windows.Input;

namespace DigitalAssetManager.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private string _currentLanguage = "uk-UA";
        private bool _isDarkTheme;

        public string CurrentLanguage
        {
            get => _currentLanguage;
            set => SetProperty(ref _currentLanguage, value);
        }

        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                SetProperty(ref _isDarkTheme, value);
                ThemeChanged?.Invoke(this, value);
            }
        }

        public ICommand SwitchToUkrainianCommand { get; }
        public ICommand SwitchToEnglishCommand { get; }
        public ICommand ToggleThemeCommand { get; }

        public event EventHandler<string>? LanguageChanged;
        public event EventHandler<bool>? ThemeChanged;

        public SettingsViewModel()
        {
            SwitchToUkrainianCommand = new RelayCommand(_ => SwitchLanguage("uk-UA"));
            SwitchToEnglishCommand = new RelayCommand(_ => SwitchLanguage("en-US"));
            ToggleThemeCommand = new RelayCommand(_ => IsDarkTheme = !IsDarkTheme);
        }

        private void SwitchLanguage(string culture)
        {
            CurrentLanguage = culture;
            LanguageChanged?.Invoke(this, culture);
        }
    }
}
