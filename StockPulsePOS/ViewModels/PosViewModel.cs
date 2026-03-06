using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StockPulsePOS.Models;
using StockPulsePOS.Services;
using System.Collections.ObjectModel;

namespace StockPulsePOS.ViewModels;

public partial class PosViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    private readonly CartService _cart;
    public CartViewModel CartViewModel { get; }

    [ObservableProperty] private string searchQuery = string.Empty;
    [ObservableProperty] private string selectedCategory = "All";
    [ObservableProperty] private bool isLoading;

    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<string> Categories { get; } = new()
    {
        "All", "Electronics", "Audio", "Peripherals", "Monitors"
    };

    private List<Product> _allProducts = new();

    public PosViewModel(DatabaseService db, CartService cart, CartViewModel cartVm)
    {
        _db = db;
        _cart = cart;
        CartViewModel = cartVm;
    }

    [RelayCommand]
    public async Task LoadProductsAsync()
    {
        IsLoading = true;
        _allProducts = await _db.GetProductsAsync();
        ApplyFilter();
        IsLoading = false;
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
                p.Sku.ToLower().Contains(q));
        }
        if (SelectedCategory != "All")
            filtered = filtered.Where(p => p.Category == SelectedCategory);

        Products.Clear();
        foreach (var p in filtered) Products.Add(p);
    }

    [RelayCommand]
    public void SetCategory(string cat) => SelectedCategory = cat;

    [RelayCommand]
    public void AddToCart(Product product)
    {
        if (product.StockQuantity > 0)
            _cart.AddProduct(product);
    }

    [RelayCommand]
    public async Task SelectCustomerAsync()
    {
        await Shell.Current.GoToAsync("customer/select");
    }
}
