using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using StockPulsePOS.Services;
using StockPulsePOS.ViewModels;
using StockPulsePOS.Views;

namespace StockPulsePOS;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

       
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<CartService>();
        builder.Services.AddSingleton<ExportService>();

       
        builder.Services.AddSingleton<CartViewModel>();
        builder.Services.AddSingleton<DashboardViewModel>();
        builder.Services.AddSingleton<PosViewModel>();
        builder.Services.AddSingleton<InventoryViewModel>();
        builder.Services.AddSingleton<ReportsViewModel>();
        builder.Services.AddTransient<ProductFormViewModel>();
        builder.Services.AddTransient<CustomerPickerViewModel>();
        builder.Services.AddSingleton<SettingsViewModel>();

      
        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddSingleton<DashboardPage>();
        builder.Services.AddSingleton<PosPage>();
        builder.Services.AddSingleton<InventoryPage>();
        builder.Services.AddSingleton<ReportsPage>();
        builder.Services.AddSingleton<SettingsPage>();
        builder.Services.AddTransient<ProductFormPage>();
        builder.Services.AddTransient<CustomerPickerPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}