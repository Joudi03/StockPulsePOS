using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StockPulsePOS.Models;
using StockPulsePOS.Services;
using System.Collections.ObjectModel;

namespace StockPulsePOS.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    private readonly CartService _cart;
    private readonly ExportService _export;

    [ObservableProperty] private int totalProducts;
    [ObservableProperty] private decimal todayRevenue;
    [ObservableProperty] private int lowStockCount;
    [ObservableProperty] private decimal totalStockValue;
    [ObservableProperty] private string currentDateTime = string.Empty;
    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string searchQuery = string.Empty;
    [ObservableProperty] private string selectedCategory = "All";
    [ObservableProperty] private string exportStatusMessage = string.Empty;
    [ObservableProperty] private bool isExportMessageVisible;

    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<string> Categories { get; } = new()
    {
        "All", "Electronics", "Audio", "Peripherals", "Monitors", "⚠ Low Stock"
    };

    private List<Product> _allProducts = new();

    public DashboardViewModel(DatabaseService db, CartService cart, ExportService export)
    {
        _db = db;
        _cart = cart;
        _export = export;
        UpdateDateTime();
        var timer = new System.Timers.Timer(60_000);
        timer.Elapsed += (_, _) => UpdateDateTime();
        timer.Start();
    }

    private void UpdateDateTime() =>
        CurrentDateTime = DateTime.Now.ToString("ddd dd MMM yyyy · HH:mm");

    [RelayCommand]
    public async Task LoadDashboardAsync()
    {
        IsLoading = true;
        try
        {
            _allProducts = await _db.GetProductsAsync();
            TotalProducts = _allProducts.Count;
            TodayRevenue = await _db.GetTodayRevenueAsync();
            LowStockCount = await _db.GetLowStockCountAsync();
            TotalStockValue = await _db.GetTotalStockValueAsync();
            ApplyFilter();
        }
        finally { IsLoading = false; }
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilter();
    partial void OnSelectedCategoryChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        var filtered = _allProducts.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var q = SearchQuery.ToLower();
            filtered = filtered.Where(p =>
                p.Name.ToLower().Contains(q) ||
                p.Sku.ToLower().Contains(q) ||
                p.Category.ToLower().Contains(q));
        }

        filtered = SelectedCategory switch
        {
            "⚠ Low Stock" => filtered.Where(p => p.Status != StockStatus.InStock),
            "All" => filtered,
            _ => filtered.Where(p => p.Category == SelectedCategory)
        };

        Products.Clear();
        foreach (var p in filtered.OrderBy(p => p.Name))
            Products.Add(p);
    }

    [RelayCommand]
    public void AddToCart(Product product)
    {
        if (product.StockQuantity > 0)
            _cart.AddProduct(product);
    }

    [RelayCommand]
    public async Task NavigateToAddAsync() =>
        await Shell.Current.GoToAsync("product/add");

    [RelayCommand]
    public async Task EditProductAsync(Product product) =>
        await Shell.Current.GoToAsync("product/edit",
            new Dictionary<string, object> { { "Product", product } });

    [RelayCommand]
    public void SetCategory(string category) => SelectedCategory = category;

    [RelayCommand]
    public async Task DeleteProductAsync(Product product)
    {
        bool confirmed = await Shell.Current.DisplayAlert(
            "Delete Product",
            $"Delete \"{product.Name}\"? This cannot be undone.",
            "Delete", "Cancel");
        if (!confirmed) return;
        await _db.DeleteProductAsync(product);
        await LoadDashboardAsync();
    }

    [RelayCommand]
    public async Task ExportCsvAsync()
    {
        try
        {
            var products = await _db.GetProductsAsync();
            var path = await _export.ExportProductsToCsvAsync(products);

            // Share the file using MAUI's Share API
            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Export Inventory",
                File = new ShareFile(path)
            });
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Export Failed", ex.Message, "OK");
        }
    }
}