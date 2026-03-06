using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace StockPulsePOS.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private const string KeyStoreName   = "settings_store_name";
    private const string KeyCurrency    = "settings_currency";
    private const string KeyVat         = "settings_vat_rate";
    private const string KeyLoyalty     = "settings_loyalty";
    private const string KeyLowStock    = "settings_low_stock";
    private const string KeyReceipt     = "settings_receipt";

    [ObservableProperty] private string storeName = "My Store";
    [ObservableProperty] private string currency = "EUR (€)";
    [ObservableProperty] private string vatRate = "19";
    [ObservableProperty] private bool loyaltyEnabled = true;
    [ObservableProperty] private bool lowStockAlertsEnabled = true;
    [ObservableProperty] private bool receiptPrintingEnabled = false;
    [ObservableProperty] private bool isSaved;

    public List<string> CurrencyOptions { get; } = new()
    {
        "EUR (€)", "USD ($)", "GBP (£)", "RON (lei)"
    };

    public SettingsViewModel() => LoadSettings();

    private void LoadSettings()
    {
        StoreName              = Preferences.Default.Get(KeyStoreName, "My Store");
        Currency               = Preferences.Default.Get(KeyCurrency, "EUR (€)");
        VatRate                = Preferences.Default.Get(KeyVat, "19");
        LoyaltyEnabled         = Preferences.Default.Get(KeyLoyalty, true);
        LowStockAlertsEnabled  = Preferences.Default.Get(KeyLowStock, true);
        ReceiptPrintingEnabled = Preferences.Default.Get(KeyReceipt, false);
    }

    [RelayCommand]
    public async Task SaveSettingsAsync()
    {
        Preferences.Default.Set(KeyStoreName, StoreName);
        Preferences.Default.Set(KeyCurrency,  Currency);
        Preferences.Default.Set(KeyVat,       VatRate);
        Preferences.Default.Set(KeyLoyalty,   LoyaltyEnabled);
        Preferences.Default.Set(KeyLowStock,  LowStockAlertsEnabled);
        Preferences.Default.Set(KeyReceipt,   ReceiptPrintingEnabled);

        IsSaved = true;
        await Task.Delay(2000);
        IsSaved = false;
    }

    [RelayCommand]
    public async Task ClearAllDataAsync()
    {
        bool confirmed = await Shell.Current.DisplayAlert(
            "Clear All Data",
            "This will delete all products, customers and transactions. Are you sure?",
            "Yes, Clear", "Cancel");

        if (!confirmed) return;

        Preferences.Default.Clear();
        LoadSettings();
        await Shell.Current.DisplayAlert("Done", "All data has been cleared.", "OK");
    }
}
