using System.Text.Json;

namespace StroyMarket;

/// <summary>Məlumatların JSON faylda saxlanması.
/// Fayl: %LocalAppData%\StroyMarket\data.json</summary>
public static class DataStore
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "StroyMarket", "data.json");

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static List<Product> Products { get; private set; } = new();
    public static List<Sale> Sales { get; private set; } = new();

    public sealed class DbModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Sale> Sales { get; set; } = new();
    }

    public static void Load()
    {
        if (File.Exists(FilePath))
        {
            var db = JsonSerializer.Deserialize<DbModel>(File.ReadAllText(FilePath), Options);
            if (db != null)
            {
                Products = db.Products ?? new();
                Sales = db.Sales ?? new();
                return;
            }
        }

        SeedSampleData();
        Save();
    }

    public static void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        var db = new DbModel { Products = Products, Sales = Sales };
        File.WriteAllText(FilePath, JsonSerializer.Serialize(db, Options));
    }

    public static int NextProductId() => Products.Count == 0 ? 1 : Products.Max(p => p.Id) + 1;
    public static int NextSaleId() => Sales.Count == 0 ? 1 : Sales.Max(s => s.Id) + 1;

    private static void SeedSampleData()
    {
        Products = new List<Product>
        {
            new() { Id = 1, Name = "Sement M500 (50 kq)", Category = "Sement və qarışıqlar", Unit = "torba", Quantity = 250, PurchasePrice = 8.20m, SalePrice = 9.80m, MinStock = 50 },
            new() { Id = 2, Name = "Qırmızı kərpic", Category = "Kərpic və bloklar", Unit = "ədəd", Quantity = 5000, PurchasePrice = 0.35m, SalePrice = 0.48m, MinStock = 1000 },
            new() { Id = 3, Name = "Armatur 12 mm", Category = "Armatur və metal", Unit = "ton", Quantity = 6.5m, PurchasePrice = 1350m, SalePrice = 1520m, MinStock = 2 },
            new() { Id = 4, Name = "Divar boyası (20 kq)", Category = "Boya və laklar", Unit = "vedrə", Quantity = 40, PurchasePrice = 38m, SalePrice = 52m, MinStock = 10 },
            new() { Id = 5, Name = "Qum", Category = "Sement və qarışıqlar", Unit = "m³", Quantity = 80, PurchasePrice = 14m, SalePrice = 20m, MinStock = 20 },
            new() { Id = 6, Name = "Taxta 50x100", Category = "Taxta materialları", Unit = "m", Quantity = 600, PurchasePrice = 2.40m, SalePrice = 3.20m, MinStock = 100 },
            new() { Id = 7, Name = "Plitə yapışdırıcısı (25 kq)", Category = "Yapışdırıcılar", Unit = "torba", Quantity = 8, PurchasePrice = 7.50m, SalePrice = 10.50m, MinStock = 15 },
        };
        Sales = new List<Sale>();
    }
}
