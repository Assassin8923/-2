using System.Collections.ObjectModel;
using System.Linq;

namespace DigitalAssetManager.Models
{
    public static class DataStore
    {
        private static int _nextId = 1;

        public static ObservableCollection<BrandAsset> Assets { get; } = new();
        public static ObservableCollection<AssetCategory> Categories { get; } = new();

        static DataStore()
        {
            SeedCategories();
            SeedAssets();
        }

        private static void SeedCategories()
        {
            Categories.Add(new AssetCategory
            {
                Id = 1, Name = "Smartphones", IconGlyph = "\uF10B", ColorHex = "#3498DB"
            });
            Categories.Add(new AssetCategory
            {
                Id = 2, Name = "Laptops", IconGlyph = "\uF109", ColorHex = "#27AE60"
            });
            Categories.Add(new AssetCategory
            {
                Id = 3, Name = "Tablets", IconGlyph = "\uF10A", ColorHex = "#E74C3C"
            });
            Categories.Add(new AssetCategory
            {
                Id = 4, Name = "Wearables", IconGlyph = "\uF2F1", ColorHex = "#F39C12"
            });
            Categories.Add(new AssetCategory
            {
                Id = 5, Name = "Audio", IconGlyph = "\uF025", ColorHex = "#8E44AD"
            });
            Categories.Add(new AssetCategory
            {
                Id = 6, Name = "TVs", IconGlyph = "\uF26C", ColorHex = "#2ECC71"
            });
        }

        private static void SeedAssets()
        {
            // Apple
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "iPhone 15 Pro Max", Brand = "Apple", CategoryId = 1, ModelName = "A3106", Price = 1199, Quantity = 15, PurchaseDate = new DateTime(2024, 9, 20), IsFavorite = true });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "iPhone 15", Brand = "Apple", CategoryId = 1, ModelName = "A3090", Price = 799, Quantity = 23, PurchaseDate = new DateTime(2024, 9, 20), IsFavorite = false });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "MacBook Pro 16\"", Brand = "Apple", CategoryId = 2, ModelName = "M3 Max", Price = 2499, Quantity = 8, PurchaseDate = new DateTime(2024, 1, 15), IsFavorite = true });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "MacBook Air M3", Brand = "Apple", CategoryId = 2, ModelName = "A3112", Price = 1299, Quantity = 12, PurchaseDate = new DateTime(2024, 3, 8), IsFavorite = false });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "iPad Pro M4", Brand = "Apple", CategoryId = 3, ModelName = "A2836", Price = 1099, Quantity = 10, PurchaseDate = new DateTime(2024, 5, 15), IsFavorite = false });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Apple Watch Ultra 2", Brand = "Apple", CategoryId = 4, ModelName = "A2982", Price = 799, Quantity = 7, PurchaseDate = new DateTime(2024, 9, 22), IsFavorite = true });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "AirPods Pro 2", Brand = "Apple", CategoryId = 5, ModelName = "A2931", Price = 249, Quantity = 30, PurchaseDate = new DateTime(2024, 9, 22), IsFavorite = false });

            // Samsung
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Galaxy S24 Ultra", Brand = "Samsung", CategoryId = 1, ModelName = "SM-S928B", Price = 1299, Quantity = 20, PurchaseDate = new DateTime(2024, 1, 31), IsFavorite = true });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Galaxy S24", Brand = "Samsung", CategoryId = 1, ModelName = "SM-S921B", Price = 799, Quantity = 18, PurchaseDate = new DateTime(2024, 1, 31), IsFavorite = false });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Galaxy Book4 Ultra", Brand = "Samsung", CategoryId = 2, ModelName = "NP961XEH", Price = 2199, Quantity = 5, PurchaseDate = new DateTime(2024, 2, 15), IsFavorite = true });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Galaxy Tab S9 Ultra", Brand = "Samsung", CategoryId = 3, ModelName = "SM-X910", Price = 1199, Quantity = 11, PurchaseDate = new DateTime(2024, 8, 11), IsFavorite = false });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Galaxy Watch6 Classic", Brand = "Samsung", CategoryId = 4, ModelName = "SM-R960", Price = 399, Quantity = 14, PurchaseDate = new DateTime(2024, 7, 26), IsFavorite = false });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Galaxy Buds2 Pro", Brand = "Samsung", CategoryId = 5, ModelName = "SM-R510", Price = 229, Quantity = 25, PurchaseDate = new DateTime(2024, 8, 11), IsFavorite = false });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Neo QLED 8K 85\"", Brand = "Samsung", CategoryId = 6, ModelName = "QN900C", Price = 5999, Quantity = 3, PurchaseDate = new DateTime(2024, 3, 1), IsFavorite = true });

            // Google
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Pixel 8 Pro", Brand = "Google", CategoryId = 1, ModelName = "GC3VE", Price = 999, Quantity = 9, PurchaseDate = new DateTime(2024, 10, 12), IsFavorite = true });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Pixel Watch 2", Brand = "Google", CategoryId = 4, ModelName = "G4TSL", Price = 349, Quantity = 6, PurchaseDate = new DateTime(2024, 10, 12), IsFavorite = false });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Pixel Buds Pro", Brand = "Google", CategoryId = 5, ModelName = "GP6V", Price = 199, Quantity = 8, PurchaseDate = new DateTime(2024, 10, 12), IsFavorite = false });

            // Xiaomi
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Xiaomi 14 Pro", Brand = "Xiaomi", CategoryId = 1, ModelName = "23116PN5BC", Price = 899, Quantity = 13, PurchaseDate = new DateTime(2024, 2, 25), IsFavorite = false });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Xiaomi Pad 6 Pro", Brand = "Xiaomi", CategoryId = 3, ModelName = "L81A", Price = 499, Quantity = 7, PurchaseDate = new DateTime(2024, 4, 15), IsFavorite = false });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Xiaomi TV Q2 65\"", Brand = "Xiaomi", CategoryId = 6, ModelName = "L65M7-Q2", Price = 799, Quantity = 4, PurchaseDate = new DateTime(2024, 6, 1), IsFavorite = false });

            // Huawei
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Huawei P60 Pro", Brand = "Huawei", CategoryId = 1, ModelName = "LNA-AL00", Price = 1099, Quantity = 5, PurchaseDate = new DateTime(2024, 3, 30), IsFavorite = false });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Huawei MateBook X Pro", Brand = "Huawei", CategoryId = 2, ModelName = "VGHH-XX", Price = 1699, Quantity = 4, PurchaseDate = new DateTime(2024, 5, 15), IsFavorite = false });
            Assets.Add(new BrandAsset { Id = _nextId++, Name = "Huawei Watch GT 4", Brand = "Huawei", CategoryId = 4, ModelName = "ANA-B19", Price = 249, Quantity = 10, PurchaseDate = new DateTime(2024, 9, 14), IsFavorite = false });
        }

        public static void AddAsset(BrandAsset asset)
        {
            asset.Id = _nextId++;
            Assets.Add(asset);
        }

        public static void RemoveAsset(BrandAsset asset)
        {
            Assets.Remove(asset);
        }

        public static BrandAsset? GetAssetById(int id)
        {
            return Assets.FirstOrDefault(a => a.Id == id);
        }

        public static AssetCategory? GetCategoryById(int id)
        {
            return Categories.FirstOrDefault(c => c.Id == id);
        }
    }
}
