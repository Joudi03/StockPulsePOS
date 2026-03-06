using SQLite;

namespace StockPulsePOS.Models;

public class Product
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Emoji { get; set; } = "📦";
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int MaxStock { get; set; } = 40;
    public int LowStockThreshold { get; set; } = 5;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Ignore]
    public StockStatus Status => StockQuantity == 0
        ? StockStatus.OutOfStock
        : StockQuantity <= LowStockThreshold
            ? StockStatus.LowStock
            : StockStatus.InStock;

    [Ignore]
    public double StockPercentage => MaxStock > 0
        ? Math.Clamp((double)StockQuantity / MaxStock, 0, 1)
        : 0;

    [Ignore]
    public decimal StockValue => Price * StockQuantity;
}

public enum StockStatus
{
    InStock,
    LowStock,
    OutOfStock
}
