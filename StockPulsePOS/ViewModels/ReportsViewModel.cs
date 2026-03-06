using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StockPulsePOS.Models;
using StockPulsePOS.Services;
using System.Collections.ObjectModel;

namespace StockPulsePOS.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty] private decimal todayRevenue;
    [ObservableProperty] private int todayTransactionCount;
    [ObservableProperty] private decimal allTimeRevenue;
    [ObservableProperty] private int allTimeCount;
    [ObservableProperty] private bool isLoading;

    public ObservableCollection<SaleTransaction> Transactions { get; } = new();

    public ReportsViewModel(DatabaseService db) => _db = db;

    [RelayCommand]
    public async Task LoadReportsAsync()
    {
        IsLoading = true;
        TodayRevenue = await _db.GetTodayRevenueAsync();
        var txns = await _db.GetTransactionsAsync(100);
        AllTimeRevenue = txns.Sum(t => t.Total);
        AllTimeCount = txns.Count;
        var today = DateTime.UtcNow.Date;
        var todayTxns = txns.Where(t => t.CompletedAt >= today).ToList();
        TodayTransactionCount = todayTxns.Count;
        Transactions.Clear();
        foreach (var t in txns) Transactions.Add(t);
        IsLoading = false;
    }
}
