using StockPulsePOS.ViewModels;

namespace StockPulsePOS.Views;

public partial class PosPage : ContentPage
{
    private readonly PosViewModel _vm;

    public PosPage(PosViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Refresh products and sync customer selection after returning from CustomerPickerPage
        _vm.CartViewModel.SyncFromCart();
        await _vm.LoadProductsCommand.ExecuteAsync(null);
    }
}
