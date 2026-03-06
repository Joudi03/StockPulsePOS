using StockPulsePOS.Views;

namespace StockPulsePOS;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("product/add", typeof(ProductFormPage));
        Routing.RegisterRoute("product/edit", typeof(ProductFormPage));
        Routing.RegisterRoute("customer/select", typeof(CustomerPickerPage));
    }
}