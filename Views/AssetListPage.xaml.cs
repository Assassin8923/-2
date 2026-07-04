using System.Windows;
using System.Windows.Controls;
using DigitalAssetManager.ViewModels;

namespace DigitalAssetManager.Views
{
    public partial class AssetListPage : Page
    {
        public AssetListViewModel ViewModel { get; }

        public AssetListPage(AssetListViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = viewModel;
        }
    }
}
