using StockPulsePOS.Models;

namespace StockPulsePOS.Services;

public class CartService
{
    private readonly List<CartItem> _items = new();
    public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

    public Customer? Customer { get; set; }
    public PaymentMethod SelectedPayment { get; set; } = PaymentMethod.Card;

    public const decimal VatRate = 0.19m;
    public const decimal LoyaltyDiscountRate = 0.01m; // 1%

    public event Action? CartChanged;

    public void AddProduct(Product product)
    {
        var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);
        if (existing is not null)
        {
            existing.IncrementQty();
        }
        else
        {
            _items.Add(new CartItem { Product = product, Quantity = 1 });
        }
        CartChanged?.Invoke();
    }

    public void RemoveItem(CartItem item)
    {
        _items.Remove(item);
        CartChanged?.Invoke();
    }

    public void IncrementItem(CartItem item)
    {
        item.IncrementQty();
        CartChanged?.Invoke();
    }

    public void DecrementItem(CartItem item)
    {
        if (item.Quantity <= 1)
            _items.Remove(item);
        else
            item.DecrementQty();
        CartChanged?.Invoke();
    }

    public void Clear()
    {
        _items.Clear();
        Customer = null;
        CartChanged?.Invoke();
    }

    public decimal Subtotal => _items.Sum(i => i.LineTotal);
    public decimal DiscountAmount => Customer is not null
        ? Math.Round(Subtotal * LoyaltyDiscountRate, 2)
        : 0m;
    public decimal DiscountedSubtotal => Subtotal - DiscountAmount;
    public decimal VatAmount => Math.Round(DiscountedSubtotal * VatRate, 2);
    public decimal Total => DiscountedSubtotal + VatAmount;
    public int ItemCount => _items.Sum(i => i.Quantity);
}
