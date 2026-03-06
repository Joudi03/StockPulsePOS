using System.Globalization;
using StockPulsePOS.Models;

namespace StockPulsePOS.Converters;

/// <summary>Converts StockStatus to a color for progress bars, pill borders, and text.</summary>
public class StockStatusColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var status = value is StockStatus s ? s : StockStatus.InStock;
        var isBg = parameter?.ToString() == "bg";
        return status switch
        {
            StockStatus.OutOfStock => isBg ? Color.FromArgb("#1Aff4560") : Color.FromArgb("#ff4560"),
            StockStatus.LowStock => isBg ? Color.FromArgb("#1Affb800") : Color.FromArgb("#ffb800"),
            _ => isBg ? Color.FromArgb("#1A00e5a0") : Color.FromArgb("#00e5a0"),
        };
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Converts StockStatus to a display string.</summary>
public class StockStatusTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is StockStatus s ? s switch
        {
            StockStatus.OutOfStock => "✕ Out of Stock",
            StockStatus.LowStock => "⚠ Low Stock",
            _ => "● In Stock",
        } : "● In Stock";
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Formats a decimal value as a Euro currency string.</summary>
public class DecimalToCurrencyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is decimal d) return $"€{d:N2}";
        if (value is double dbl) return $"€{dbl:N2}";
        if (value is int i) return $"€{i:N2}";
        return "€0.00";
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Returns AccentColor border when selected payment method matches the converter parameter.</summary>
public class PaymentMethodActiveConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var selected = value is PaymentMethod pm ? pm switch
        {
            PaymentMethod.Cash => "Cash",
            PaymentMethod.MobilePay => "Mobile",
            _ => "Card",
        } : "Card";
        return selected == parameter?.ToString()
            ? Color.FromArgb("#00e5a0")
            : Color.FromArgb("#2a2a3a");
    }
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Returns true when stock quantity is greater than 0 (product available).</summary>
public class StockAvailableConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is int i && i > 0;
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Returns true when stock quantity equals 0 (out of stock). Used to show the Out of Stock label.</summary>
public class OutOfStockConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is int i && i == 0;
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Inverts a boolean. Used for IsVisible toggling (e.g. show button only when NOT saved).</summary>
public class InverseBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;
}