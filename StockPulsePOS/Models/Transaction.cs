using SQLite;

namespace StockPulsePOS.Models;

public class CartItem
{
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; } = 1;

    public decimal LineTotal => Product.Price * Quantity;

    public void IncrementQty() => Quantity++;
    public void DecrementQty() { if (Quantity > 1) Quantity--; }
}

public class Customer
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int LoyaltyPoints { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Ignore]
    public string Initials => Name.Length >= 2
        ? $"{Name[0]}{Name.Split(' ').LastOrDefault()?[0] ?? Name[1]}".ToUpper()
        : Name.Length > 0 ? Name[0..1].ToUpper() : "?";
}

public class SaleTransaction
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public int? CustomerId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal VatAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Completed";
}

public class TransactionLine
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public int TransactionId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

public enum PaymentMethod
{
    Card,
    Cash,
    MobilePay
}
