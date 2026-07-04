using System.Windows;
using System.Windows.Controls;
using DigitalAssetManager.ViewModels;

namespace DigitalAssetManager.Views
{
    public partial class HomePage : Page
    {
        public HomeViewModel ViewModel { get; }

        public HomePage(HomeViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = viewModel;
        }
    }
}
