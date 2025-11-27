namespace NorbitPizza.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public decimal TotalTrx { get; set; }
    public decimal TotalUsdt { get; set; }
    public string Status { get; set; } = "New";
    public string? CustomerWallet { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public string Address { get; set; } = string.Empty;
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int PizzaId { get; set; }
    public string PizzaName { get; set; } = string.Empty;
    public decimal PriceTrx { get; set; }
}