using StockPulsePOS.Models;
using StockPulsePOS.ViewModels;

namespace StockPulsePOS.Views;

[QueryProperty(nameof(EditProduct), "Product")]
public partial class ProductFormPage : ContentPage
{
    private readonly ProductFormViewModel _vm;

    public Product? EditProduct
    {
        set
        {
            _vm.LoadProduct(value);
        }
    }

    public ProductFormPage(ProductFormViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        _vm.Saved += async () =>
        {
            await Shell.Current.DisplayAlert("Saved", "Product saved successfully!", "OK");
            await Shell.Current.GoToAsync("..");
        };
        _vm.Cancelled += async () => await Shell.Current.GoToAsync("..");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // If navigating to Add (no QueryProperty set), reset the form
        if (!_vm.IsEditing)
            _vm.LoadProduct(null);
    }
}

