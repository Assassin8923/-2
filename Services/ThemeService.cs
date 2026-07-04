using System.Linq;
using System.Windows;

namespace DigitalAssetManager.Services
{
    public class ThemeService
    {
        private readonly ResourceDictionary _themeDictionary;
        private bool _isDarkTheme;

        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                if (_isDarkTheme == value) return;
                _isDarkTheme = value;
                ApplyTheme();
            }
        }

        public ThemeService()
        {
            _themeDictionary = new ResourceDictionary();
            Application.Current.Resources.MergedDictionaries.Add(_themeDictionary);
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            var themeName = _isDarkTheme ? "DarkTheme.xaml" : "LightTheme.xaml";
            _themeDictionary.Source = new Uri($"Resources/{themeName}", UriKind.Relative);
        }
    }
}
