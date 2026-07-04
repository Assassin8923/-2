using System.Windows;
using System.Windows.Controls;
using DigitalAssetManager.ViewModels;

namespace DigitalAssetManager.Views
{
    public partial class AssetDetailPage : Page
    {
        public AssetDetailViewModel ViewModel { get; }

        public AssetDetailPage(AssetDetailViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = viewModel;

            var key = viewModel.IsNew ? "AddAssetTitle" : "EditAssetTitle";
            var title = Application.Current?.TryFindResource(key) as string;
            DetailTitle.Text = title ?? (viewModel.IsNew ? "Add Asset" : "Edit Asset");
        }
    }
}
