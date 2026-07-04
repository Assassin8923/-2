using System.Windows;
using System.Windows.Controls;
using DigitalAssetManager.Models;
using DigitalAssetManager.ViewModels;
using DigitalAssetManager.Views;
using NavService = DigitalAssetManager.Services.NavigationService;

namespace DigitalAssetManager
{
    public partial class MainWindow : Window
    {
        private readonly NavService _navigationService;
        private readonly Services.LocalizationService _localizationService;
        private readonly Services.ThemeService _themeService;
        private bool _isUkrainian = true;

        private HomeViewModel HomeVM { get; }
        private AssetListViewModel AssetListVM { get; }
        private SettingsViewModel SettingsVM { get; }

        public MainWindow()
        {
            InitializeComponent();

            HomeVM = new HomeViewModel();
            AssetListVM = new AssetListViewModel();
            SettingsVM = new SettingsViewModel();
            _themeService = new Services.ThemeService();

            _localizationService = new DigitalAssetManager.Services.LocalizationService();
            _localizationService.SetCulture("uk-UA");

            _navigationService = new NavService(MainFrame);
            RegisterPages();

            HomeVM.AddAssetCommand = new RelayCommand(_ =>
            {
                var newAsset = new BrandAsset();
                NavigateToAssetDetail(newAsset, true);
            });

            AssetListVM.AssetAddedRequested += (_, asset) => NavigateToAssetDetail(asset, true);
            AssetListVM.AssetEditedRequested += (_, asset) => NavigateToAssetDetail(asset, false);
            SettingsVM.LanguageChanged += (_, culture) =>
            {
                _isUkrainian = culture == "uk-UA";
                _localizationService.SetCulture(culture);
            };
            SettingsVM.ThemeChanged += (_, isDark) =>
            {
                _themeService.IsDarkTheme = isDark;
            };

            NavHome_Click(this, new RoutedEventArgs());
        }

        private void RegisterPages()
        {
            _navigationService.RegisterPage("Home", _ =>
            {
                HomeVM.RefreshStats();
                return new HomePage(HomeVM);
            });

            _navigationService.RegisterPage("Assets", _ =>
            {
                AssetListVM.ApplyFilters();
                return new AssetListPage(AssetListVM);
            });

            _navigationService.RegisterPage("Settings", _ => new SettingsPage(SettingsVM));
        }

        private void NavigateToAssetDetail(BrandAsset asset, bool isNew)
        {
            var detailVM = new AssetDetailViewModel(asset, isNew);
            detailVM.Saved += (_, _) =>
            {
                if (MainFrame.CanGoBack)
                    MainFrame.GoBack();
                AssetListVM.ApplyFilters();
            };
            detailVM.Cancelled += (_, _) =>
            {
                if (MainFrame.CanGoBack)
                    MainFrame.GoBack();
            };
            var detailPage = new AssetDetailPage(detailVM);
            MainFrame.Navigate(detailPage);
        }

        private void NavHome_Click(object sender, RoutedEventArgs e)
        {
            HomeVM.RefreshStats();
            _navigationService.NavigateTo("Home");
        }

        private void NavAssets_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateTo("Assets");
        }

        private void NavSettings_Click(object sender, RoutedEventArgs e)
        {
            _navigationService.NavigateTo("Settings");
        }

        private void LangSwitchBtn_Click(object sender, RoutedEventArgs e)
        {
            _isUkrainian = !_isUkrainian;
            _localizationService.SetCulture(_isUkrainian ? "uk-UA" : "en-US");
        }
    }
}
