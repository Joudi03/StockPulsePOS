using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StockPulsePOS.Models;
using StockPulsePOS.Services;
using System.Collections.ObjectModel;

namespace StockPulsePOS.ViewModels;

public partial class CustomerPickerViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    private readonly CartService _cart;

    [ObservableProperty] private string searchQuery = string.Empty;
    [ObservableProperty] private bool isLoading;

    public ObservableCollection<Customer> Customers { get; } = new();
    private List<Customer> _all = new();

    public event Action? Done;

    public CustomerPickerViewModel(DatabaseService db, CartService cart)
    {
        _db = db;
        _cart = cart;
    }

    [RelayCommand]
    public async Task LoadCustomersAsync()
    {
        IsLoading = true;
        _all = await _db.GetCustomersAsync();
        ApplyFilter();
        IsLoading = false;
    }

    partial void OnSearchQueryChanged(string v) => ApplyFilter();

    private void ApplyFilter()
    {
        var f = _all.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var q = SearchQuery.ToLower();
            f = f.Where(c => c.Name.ToLower().Contains(q) || c.Email.ToLower().Contains(q));
        }
        Customers.Clear();
        foreach (var c in f) Customers.Add(c);
    }

    [RelayCommand]
    public void SelectCustomer(Customer customer)
    {
        _cart.Customer = customer;
        Done?.Invoke();
    }

    [RelayCommand]
    public void SelectGuest()
    {
        _cart.Customer = null;
        Done?.Invoke();
    }
}
