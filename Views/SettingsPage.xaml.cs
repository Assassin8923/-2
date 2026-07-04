using System.Windows;
using System.Windows.Controls;
using DigitalAssetManager.ViewModels;

namespace DigitalAssetManager.Views
{
    public partial class SettingsPage : Page
    {
        public SettingsViewModel ViewModel { get; }

        public SettingsPage(SettingsViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = viewModel;
        }
    }
}
