using System.Text.Json.Serialization;

namespace StroyMarket;

/// <summary>Anbardakı məhsul (tikinti materialı).</summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal MinStock { get; set; }

    [JsonIgnore] public bool IsLow => Quantity <= MinStock;
    [JsonIgnore] public string DisplayText => $"{Name} ({Unit})";
}

/// <summary>Satışdakı bir sətir.</summary>
public class SaleItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal PurchasePrice { get; set; }

    [JsonIgnore] public decimal Total => Quantity * UnitPrice;
    [JsonIgnore] public decimal Profit => (UnitPrice - PurchasePrice) * Quantity;

    public SaleItem Clone() => new()
    {
        ProductId = ProductId,
        ProductName = ProductName,
        Unit = Unit,
        Quantity = Quantity,
        UnitPrice = UnitPrice,
        PurchasePrice = PurchasePrice
    };
}

/// <summary>Tamamlanmış satış (qaimə).</summary>
public class Sale
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Customer { get; set; } = string.Empty;
    public List<SaleItem> Items { get; set; } = new();

    [JsonIgnore] public decimal Total => Items.Sum(i => i.Total);
    [JsonIgnore] public decimal Profit => Items.Sum(i => i.Profit);
}
