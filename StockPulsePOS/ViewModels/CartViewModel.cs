using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StockPulsePOS.Models;
using StockPulsePOS.Services;
using System.Collections.ObjectModel;

namespace StockPulsePOS.ViewModels;

public partial class CartViewModel : ObservableObject
{
    private readonly CartService _cart;
    private readonly DatabaseService _db;

    [ObservableProperty] private decimal subtotal;
    [ObservableProperty] private decimal vatAmount;
    [ObservableProperty] private decimal discountAmount;
    [ObservableProperty] private decimal total;
    [ObservableProperty] private int itemCount;
    [ObservableProperty] private bool hasDiscount;
    [ObservableProperty] private Customer? selectedCustomer;
    [ObservableProperty] private PaymentMethod selectedPayment = PaymentMethod.Card;
    [ObservableProperty] private bool isPaymentSuccessVisible;

    public ObservableCollection<CartItem> Items { get; } = new();

    public CartViewModel(CartService cart, DatabaseService db)
    {
        _cart = cart;
        _db = db;
        _cart.CartChanged += Refresh;
    }

    private void Refresh()
    {
        Items.Clear();
        foreach (var item in _cart.Items)
            Items.Add(item);

        Subtotal = _cart.Subtotal;
        DiscountAmount = _cart.DiscountAmount;
        VatAmount = _cart.VatAmount;
        Total = _cart.Total;
        ItemCount = _cart.ItemCount;
        HasDiscount = _cart.Customer is not null;
        SelectedCustomer = _cart.Customer;
    }

    // Called from PosPage.OnAppearing to pick up customer changes after navigation
    public void SyncFromCart() => Refresh();

    [RelayCommand]
    public void IncrementItem(CartItem item)
    {
        _cart.IncrementItem(item);
    }

    [RelayCommand]
    public void DecrementItem(CartItem item)
    {
        _cart.DecrementItem(item);
    }

    [RelayCommand]
    public void RemoveItem(CartItem item)
    {
        _cart.RemoveItem(item);
    }

    [RelayCommand]
    public void SetPaymentMethod(string method)
    {
        SelectedPayment = method switch
        {
            "Cash" => PaymentMethod.Cash,
            "Mobile" => PaymentMethod.MobilePay,
            _ => PaymentMethod.Card
        };
        _cart.SelectedPayment = SelectedPayment;
    }

    [RelayCommand]
    public async Task ProcessPaymentAsync()
    {
        if (!_cart.Items.Any()) return;

        var transaction = new SaleTransaction
        {
            CustomerId = _cart.Customer?.Id,
            Subtotal = _cart.Subtotal,
            VatAmount = _cart.VatAmount,
            DiscountAmount = _cart.DiscountAmount,
            Total = _cart.Total,
            PaymentMethod = _cart.SelectedPayment,
            CompletedAt = DateTime.UtcNow,
            Status = "Completed"
        };

        await _db.SaveTransactionAsync(transaction);

        var lines = _cart.Items.Select(i => new TransactionLine
        {
            TransactionId = transaction.Id,
            ProductId = i.Product.Id,
            ProductName = i.Product.Name,
            UnitPrice = i.Product.Price,
            Quantity = i.Quantity,
            LineTotal = i.LineTotal
        }).ToList();

        await _db.SaveTransactionLinesAsync(lines);

        // Deduct stock
        foreach (var item in _cart.Items)
        {
            item.Product.StockQuantity = Math.Max(0, item.Product.StockQuantity - item.Quantity);
            await _db.SaveProductAsync(item.Product);
        }

        // Add loyalty points (10 pts per euro)
        if (_cart.Customer is not null)
        {
            _cart.Customer.LoyaltyPoints += (int)(_cart.Total * 0.1m);
            await _db.SaveCustomerAsync(_cart.Customer);
        }

        _cart.Clear();

        IsPaymentSuccessVisible = true;
        await Task.Delay(2200);
        IsPaymentSuccessVisible = false;
    }

    [RelayCommand]
    public void SetCustomer(Customer? customer)
    {
        _cart.Customer = customer;
        Refresh();
    }
}
