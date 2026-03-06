using StockPulsePOS.Models;

namespace StockPulsePOS.Services;

public class ExportService
{
    /// <summary>Exports product list to CSV and returns the file path.</summary>
    public async Task<string> ExportProductsToCsvAsync(List<Product> products)
    {
        var fileName = $"stockpulse_inventory_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
        var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

        var lines = new List<string>
        {
            "Name,SKU,Category,Price,Stock,Status,StockValue"
        };

        foreach (var p in products)
        {
            lines.Add($"\"{p.Name}\",\"{p.Sku}\",\"{p.Category}\"," +
                      $"{p.Price:F2},{p.StockQuantity},{p.Status},{p.StockValue:F2}");
        }

        await File.WriteAllLinesAsync(filePath, lines);
        return filePath;
    }

    /// <summary>Exports transactions to CSV and returns the file path.</summary>
    public async Task<string> ExportTransactionsToCsvAsync(List<SaleTransaction> transactions)
    {
        var fileName = $"stockpulse_transactions_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
        var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

        var lines = new List<string>
        {
            "Date,Total,Subtotal,VAT,Discount,PaymentMethod,Status"
        };

        foreach (var t in transactions)
        {
            lines.Add($"{t.CompletedAt:yyyy-MM-dd HH:mm},{t.Total:F2}," +
                      $"{t.Subtotal:F2},{t.VatAmount:F2},{t.DiscountAmount:F2}," +
                      $"{t.PaymentMethod},{t.Status}");
        }

        await File.WriteAllLinesAsync(filePath, lines);
        return filePath;
    }
}
