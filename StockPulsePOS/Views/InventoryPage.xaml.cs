using StockPulsePOS.ViewModels;

namespace StockPulsePOS.Views;

public partial class InventoryPage : ContentPage
{
    public InventoryPage(InventoryViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is InventoryViewModel vm)
            await vm.LoadProductsCommand.ExecuteAsync(null);
    }
}
