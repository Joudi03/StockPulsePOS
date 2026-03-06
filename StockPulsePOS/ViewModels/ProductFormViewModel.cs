using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StockPulsePOS.Models;
using StockPulsePOS.Services;
using System.Collections.ObjectModel;

namespace StockPulsePOS.ViewModels;

public partial class ProductFormViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private string sku = string.Empty;
    [ObservableProperty] private string category = "Electronics";
    [ObservableProperty] private string emoji = "📦";
    [ObservableProperty] private decimal price;
    [ObservableProperty] private int stockQuantity;
    [ObservableProperty] private int maxStock = 40;
    [ObservableProperty] private int lowStockThreshold = 5;
    [ObservableProperty] private bool isEditing;
    [ObservableProperty] private string title = "Add Product";

    private int _editId;

    public ObservableCollection<string> Categories { get; } = new()
    {
        "Electronics", "Audio", "Peripherals", "Monitors", "Other"
    };

    public ObservableCollection<string> EmojiOptions { get; } = new()
    {
        "📦", "💻", "📱", "🎧", "🖥️", "⌨️", "🖱️", "📲", "🎵", "📷", "🎮", "📺"
    };

    public event Action? Saved;
    public event Action? Cancelled;

    public ProductFormViewModel(DatabaseService db)
    {
        _db = db;
    }

    public void LoadProduct(Product? product)
    {
        if (product is not null)
        {
            _editId = product.Id;
            Name = product.Name;
            Sku = product.Sku;
            Category = product.Category;
            Emoji = product.Emoji;
            Price = product.Price;
            StockQuantity = product.StockQuantity;
            MaxStock = product.MaxStock;
            LowStockThreshold = product.LowStockThreshold;
            IsEditing = true;
            Title = "Edit Product";
        }
        else
        {
            _editId = 0;
            Name = string.Empty;
            Sku = string.Empty;
            Category = "Electronics";
            Emoji = "📦";
            Price = 0;
            StockQuantity = 0;
            MaxStock = 40;
            LowStockThreshold = 5;
            IsEditing = false;
            Title = "Add Product";
        }
    }

    [RelayCommand]
    public async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || Price <= 0) return;

        var product = new Product
        {
            Id = _editId,
            Name = Name.Trim(),
            Sku = Sku.Trim(),
            Category = Category,
            Emoji = Emoji,
            Price = Price,
            StockQuantity = StockQuantity,
            MaxStock = MaxStock,
            LowStockThreshold = LowStockThreshold
        };

        await _db.SaveProductAsync(product);
        Saved?.Invoke();
    }

    [RelayCommand]
    public void Cancel() => Cancelled?.Invoke();
}
