using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DigitalAssetManager.Models
{
    public class BrandAsset : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _id;
        private string _name = string.Empty;
        private string _brand = string.Empty;
        private int _categoryId;
        private string _modelName = string.Empty;
        private decimal _price;
        private int _quantity;
        private DateTime _purchaseDate;
        private string? _notes;
        private bool _isFavorite;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Brand
        {
            get => _brand;
            set { _brand = value; OnPropertyChanged(); }
        }

        public int CategoryId
        {
            get => _categoryId;
            set { _categoryId = value; OnPropertyChanged(); }
        }

        public string ModelName
        {
            get => _modelName;
            set { _modelName = value; OnPropertyChanged(); }
        }

        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        public int Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(); }
        }

        public DateTime PurchaseDate
        {
            get => _purchaseDate;
            set { _purchaseDate = value; OnPropertyChanged(); }
        }

        public string? Notes
        {
            get => _notes;
            set { _notes = value; OnPropertyChanged(); }
        }

        public bool IsFavorite
        {
            get => _isFavorite;
            set { _isFavorite = value; OnPropertyChanged(); }
        }

        public string PriceFormatted => $"{_price:N2} $";

        public decimal TotalValue => _price * _quantity;

        public BrandAsset()
        {
            _purchaseDate = DateTime.Now;
            _categoryId = 1;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                return columnName switch
                {
                    nameof(Name) when string.IsNullOrWhiteSpace(_name) => "Name is required",
                    nameof(Name) when _name.Length > 100 => "Name must be 100 characters or less",
                    nameof(Brand) when string.IsNullOrWhiteSpace(_brand) => "Brand is required",
                    nameof(Price) when _price < 0 => "Price cannot be negative",
                    nameof(Quantity) when _quantity < 0 => "Quantity cannot be negative",
                    _ => string.Empty
                };
            }
        }
    }
}
