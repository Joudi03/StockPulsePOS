using SQLite;
using StockPulsePOS.Models;

namespace StockPulsePOS.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _db;
    private static readonly SemaphoreSlim _semaphore = new(1, 1);

    private async Task<SQLiteAsyncConnection> GetDbAsync()
    {
        if (_db is not null) return _db;

        await _semaphore.WaitAsync();
        try
        {
            if (_db is not null) return _db;
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "stockpulse.db3");
            _db = new SQLiteAsyncConnection(dbPath,
                SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
            await _db.CreateTableAsync<Product>();
            await _db.CreateTableAsync<Customer>();
            await _db.CreateTableAsync<SaleTransaction>();
            await _db.CreateTableAsync<TransactionLine>();
            await SeedAsync(_db);
        }
        finally
        {
            _semaphore.Release();
        }
        return _db;
    }

    private static async Task SeedAsync(SQLiteAsyncConnection db)
    {
        var count = await db.Table<Product>().CountAsync();
        if (count > 0) return;

        var products = new List<Product>
        {
            new() { Name = "MacBook Air M3", Sku = "APPLE-MBA-M3-256", Category = "Electronics", Emoji = "💻", Price = 1299m, StockQuantity = 18, MaxStock = 25, LowStockThreshold = 5 },
            new() { Name = "iPhone 16 Pro Max", Sku = "APPLE-IP16PM-256", Category = "Electronics", Emoji = "📱", Price = 1449m, StockQuantity = 3, MaxStock = 20, LowStockThreshold = 5 },
            new() { Name = "Sony WH-1000XM5", Sku = "SONY-WH1000XM5-BK", Category = "Audio", Emoji = "🎧", Price = 349m, StockQuantity = 22, MaxStock = 40, LowStockThreshold = 5 },
            new() { Name = "Keychron Q1 Pro", Sku = "KEY-Q1PRO-RGB", Category = "Peripherals", Emoji = "⌨️", Price = 199m, StockQuantity = 0, MaxStock = 15, LowStockThreshold = 3 },
            new() { Name = "LG UltraWide 34\"", Sku = "LG-34WP65C-B", Category = "Monitors", Emoji = "🖥️", Price = 529m, StockQuantity = 35, MaxStock = 40, LowStockThreshold = 5 },
            new() { Name = "iPad Pro M4", Sku = "APPLE-IPP-M4-256", Category = "Electronics", Emoji = "📲", Price = 999m, StockQuantity = 12, MaxStock = 20, LowStockThreshold = 4 },
            new() { Name = "Samsung Galaxy S25 Ultra", Sku = "SAM-S25U-256-BK", Category = "Electronics", Emoji = "📱", Price = 1199m, StockQuantity = 7, MaxStock = 20, LowStockThreshold = 5 },
            new() { Name = "Logitech MX Master 3S", Sku = "LOGI-MXM3S-GR", Category = "Peripherals", Emoji = "🖱️", Price = 99m, StockQuantity = 28, MaxStock = 50, LowStockThreshold = 8 },
            new() { Name = "Dell XPS 15 OLED", Sku = "DELL-XPS15-I9-1TB", Category = "Electronics", Emoji = "💻", Price = 2199m, StockQuantity = 4, MaxStock = 10, LowStockThreshold = 3 },
            new() { Name = "AirPods Pro 2", Sku = "APPLE-APP2-USB-C", Category = "Audio", Emoji = "🎵", Price = 279m, StockQuantity = 45, MaxStock = 60, LowStockThreshold = 10 },
        };

        await db.InsertAllAsync(products);

        var customers = new List<Customer>
        {
            new() { Name = "Andrei Mihalache", Email = "andrei@example.com", Phone = "+40 721 234 567", LoyaltyPoints = 1240 },
            new() { Name = "Maria Ionescu", Email = "maria@example.com", Phone = "+40 722 345 678", LoyaltyPoints = 890 },
            new() { Name = "Ion Popescu", Email = "ion@example.com", Phone = "+40 723 456 789", LoyaltyPoints = 2100 },
        };

        await db.InsertAllAsync(customers);
    }

    // Products
    public async Task<List<Product>> GetProductsAsync() =>
        await (await GetDbAsync()).Table<Product>().OrderBy(p => p.Name).ToListAsync();

    public async Task<List<Product>> GetProductsByCategoryAsync(string category) =>
        await (await GetDbAsync()).Table<Product>().Where(p => p.Category == category).ToListAsync();

    public async Task<List<Product>> SearchProductsAsync(string query)
    {
        var db = await GetDbAsync();
        var q = query.ToLower();
        return await db.Table<Product>()
            .Where(p => p.Name.ToLower().Contains(q) || p.Sku.ToLower().Contains(q))
            .ToListAsync();
    }

    public async Task<int> SaveProductAsync(Product product)
    {
        product.UpdatedAt = DateTime.UtcNow;
        var db = await GetDbAsync();
        return product.Id > 0
            ? await db.UpdateAsync(product)
            : await db.InsertAsync(product);
    }

    public async Task<int> DeleteProductAsync(Product product) =>
        await (await GetDbAsync()).DeleteAsync(product);

    // Customers
    public async Task<List<Customer>> GetCustomersAsync() =>
        await (await GetDbAsync()).Table<Customer>().ToListAsync();

    public async Task<int> SaveCustomerAsync(Customer customer) =>
        customer.Id > 0
            ? await (await GetDbAsync()).UpdateAsync(customer)
            : await (await GetDbAsync()).InsertAsync(customer);

    // Transactions
    public async Task<int> SaveTransactionAsync(SaleTransaction transaction) =>
        await (await GetDbAsync()).InsertAsync(transaction);

    public async Task SaveTransactionLinesAsync(List<TransactionLine> lines) =>
        await (await GetDbAsync()).InsertAllAsync(lines);

    public async Task<List<SaleTransaction>> GetTransactionsAsync(int limit = 50) =>
        await (await GetDbAsync()).Table<SaleTransaction>()
            .OrderByDescending(t => t.CompletedAt).Take(limit).ToListAsync();

    // Dashboard stats
    public async Task<decimal> GetTodayRevenueAsync()
    {
        var db = await GetDbAsync();
        var today = DateTime.UtcNow.Date;
        var txns = await db.Table<SaleTransaction>()
            .Where(t => t.CompletedAt >= today && t.Status == "Completed")
            .ToListAsync();
        return txns.Sum(t => t.Total);
    }

    public async Task<int> GetLowStockCountAsync()
    {
        var db = await GetDbAsync();
        var products = await db.Table<Product>().ToListAsync();
        return products.Count(p => p.StockQuantity > 0 && p.StockQuantity <= p.LowStockThreshold);
    }

    public async Task<decimal> GetTotalStockValueAsync()
    {
        var products = await (await GetDbAsync()).Table<Product>().ToListAsync();
        return products.Sum(p => p.StockValue);
    }
}
