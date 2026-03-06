using StockPulsePOS.ViewModels;

namespace StockPulsePOS.Views;

public partial class ReportsPage : ContentPage
{
    public ReportsPage(ReportsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ReportsViewModel vm)
            await vm.LoadReportsCommand.ExecuteAsync(null);
    }
}
