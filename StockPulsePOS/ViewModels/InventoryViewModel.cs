using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StockPulsePOS.Models;
using StockPulsePOS.Services;
using System.Collections.ObjectModel;

namespace StockPulsePOS.ViewModels;

public partial class InventoryViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty] private int totalProducts;
    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string searchQuery = string.Empty;
    [ObservableProperty] private string selectedCategory = "All";

    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<string> Categories { get; } = new()
    {
        "All", "Electronics", "Audio", "Peripherals", "Monitors", "⚠ Low Stock"
    };

    private List<Product> _all = new();

    public InventoryViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task LoadProductsAsync()
    {
        IsLoading = true;
        _all = await _db.GetProductsAsync();
        TotalProducts = _all.Count;
        ApplyFilter();
        IsLoading = false;
    }

    partial void OnSearchQueryChanged(string v) => ApplyFilter();
    partial void OnSelectedCategoryChanged(string v) => ApplyFilter();

    private void ApplyFilter()
    {
        var f = _all.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var q = SearchQuery.ToLower();
            f = f.Where(p => p.Name.ToLower().Contains(q) || p.Sku.ToLower().Contains(q));
        }
        f = SelectedCategory switch
        {
            "⚠ Low Stock" => f.Where(p => p.Status != StockStatus.InStock),
            "All" => f,
            _ => f.Where(p => p.Category == SelectedCategory)
        };
        Products.Clear();
        foreach (var p in f) Products.Add(p);
    }

    [RelayCommand]
    public void SetCategory(string cat) => SelectedCategory = cat;

    [RelayCommand]
    public async Task NavigateToAddAsync() =>
        await Shell.Current.GoToAsync("product/add");

    [RelayCommand]
    public async Task EditProductAsync(Product product) =>
        await Shell.Current.GoToAsync("product/edit",
            new Dictionary<string, object> { { "Product", product } });

    [RelayCommand]
    public async Task DeleteProductAsync(Product product)
    {
        bool confirmed = await Shell.Current.DisplayAlert(
            "Delete Product",
            $"Delete \"{product.Name}\"? This cannot be undone.",
            "Delete", "Cancel");
        if (!confirmed) return;
        await _db.DeleteProductAsync(product);
        await LoadProductsAsync();
    }
}
