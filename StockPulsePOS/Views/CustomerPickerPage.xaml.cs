using StockPulsePOS.ViewModels;

namespace StockPulsePOS.Views;

public partial class CustomerPickerPage : ContentPage
{
    public CustomerPickerPage(CustomerPickerViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        vm.Done += async () => await Shell.Current.GoToAsync("..");
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is CustomerPickerViewModel vm)
            await vm.LoadCustomersCommand.ExecuteAsync(null);
    }
}
