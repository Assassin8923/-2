using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using DigitalAssetManager.Models;

namespace DigitalAssetManager.ViewModels
{
    public class CategoryFilterItem
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
    }

    public class AssetListViewModel : BaseViewModel
    {
        private ObservableCollection<BrandAsset> _assets;
        private ObservableCollection<BrandAsset> _filteredAssets;
        private BrandAsset? _selectedAsset;
        private string _searchText = string.Empty;
        private CategoryFilterItem? _selectedCategoryFilter;
        private string? _sortColumn;
        private bool _sortAscending;
        private readonly RelayCommand _editCommand;
        private readonly RelayCommand _deleteCommand;

        public ObservableCollection<AssetCategory> Categories => DataStore.Categories;
        public ObservableCollection<CategoryFilterItem> CategoryFilters { get; } = new();

        public ObservableCollection<BrandAsset> FilteredAssets
        {
            get => _filteredAssets;
            set => SetProperty(ref _filteredAssets, value);
        }

        public BrandAsset? SelectedAsset
        {
            get => _selectedAsset;
            set
            {
                SetProperty(ref _selectedAsset, value);
                _editCommand.OnCanExecuteChanged();
                _deleteCommand.OnCanExecuteChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
                ApplyFilters();
            }
        }

        public CategoryFilterItem? SelectedCategoryFilter
        {
            get => _selectedCategoryFilter;
            set
            {
                SetProperty(ref _selectedCategoryFilter, value);
                ApplyFilters();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand => _editCommand;
        public ICommand DeleteCommand => _deleteCommand;
        public ICommand RefreshCommand { get; }
        public ICommand SortCommand { get; }
        public ICommand ToggleFavoriteCommand { get; }

        public event EventHandler<BrandAsset>? AssetAddedRequested;
        public event EventHandler<BrandAsset>? AssetEditedRequested;

        public AssetListViewModel()
        {
            _assets = DataStore.Assets;
            _filteredAssets = new ObservableCollection<BrandAsset>(_assets);

            BuildCategoryFilters();

            AddCommand = new RelayCommand(_ =>
            {
                var asset = new BrandAsset();
                AssetAddedRequested?.Invoke(this, asset);
            });
            _editCommand = new RelayCommand(_ =>
            {
                if (_selectedAsset != null)
                    AssetEditedRequested?.Invoke(this, _selectedAsset);
            }, _ => _selectedAsset != null);
            _deleteCommand = new RelayCommand(_ =>
            {
                if (_selectedAsset != null)
                {
                    var result = System.Windows.MessageBox.Show(
                        "Are you sure you want to delete this asset?",
                        "Confirm Delete",
                        System.Windows.MessageBoxButton.YesNo,
                        System.Windows.MessageBoxImage.Warning);
                    if (result == System.Windows.MessageBoxResult.Yes)
                    {
                        DataStore.RemoveAsset(_selectedAsset);
                        SelectedAsset = null;
                        ApplyFilters();
                    }
                }
            }, _ => _selectedAsset != null);
            RefreshCommand = new RelayCommand(_ => ApplyFilters());
            SortCommand = new RelayCommand(OnSort);
            ToggleFavoriteCommand = new RelayCommand(parameter =>
            {
                if (parameter is BrandAsset asset)
                    asset.IsFavorite = !asset.IsFavorite;
            });

            DataStore.Assets.CollectionChanged += (_, _) => ApplyFilters();
        }

        private void BuildCategoryFilters()
        {
            CategoryFilters.Clear();
            CategoryFilters.Add(new CategoryFilterItem { Id = 0, DisplayName = "All Categories" });
            foreach (var cat in DataStore.Categories)
                CategoryFilters.Add(new CategoryFilterItem { Id = cat.Id, DisplayName = cat.Name });
            _selectedCategoryFilter = CategoryFilters.FirstOrDefault();
        }

        public void ApplyFilters()
        {
            var filtered = _assets.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                var search = _searchText.ToLower();
                filtered = filtered.Where(a =>
                    a.Name.ToLower().Contains(search) ||
                    a.Brand.ToLower().Contains(search) ||
                    (a.ModelName?.ToLower().Contains(search) ?? false));
            }

            if (_selectedCategoryFilter != null && _selectedCategoryFilter.Id > 0)
                filtered = filtered.Where(a => a.CategoryId == _selectedCategoryFilter.Id);

            if (!string.IsNullOrEmpty(_sortColumn))
            {
                filtered = _sortColumn switch
                {
                    "Name" => _sortAscending ? filtered.OrderBy(a => a.Name) : filtered.OrderByDescending(a => a.Name),
                    "Brand" => _sortAscending ? filtered.OrderBy(a => a.Brand) : filtered.OrderByDescending(a => a.Brand),
                    "Price" => _sortAscending ? filtered.OrderBy(a => a.Price) : filtered.OrderByDescending(a => a.Price),
                    "Quantity" => _sortAscending ? filtered.OrderBy(a => a.Quantity) : filtered.OrderByDescending(a => a.Quantity),
                    _ => filtered.OrderByDescending(a => a.PurchaseDate)
                };
            }
            else
                filtered = filtered.OrderByDescending(a => a.PurchaseDate);

            FilteredAssets = new ObservableCollection<BrandAsset>(filtered);
        }

        private void OnSort(object? parameter)
        {
            if (parameter is string column)
            {
                if (_sortColumn == column)
                    _sortAscending = !_sortAscending;
                else
                {
                    _sortColumn = column;
                    _sortAscending = true;
                }
                ApplyFilters();
            }
        }
    }
}
