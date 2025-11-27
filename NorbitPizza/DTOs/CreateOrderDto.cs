
namespace NorbitPizza.DTOs;

public class CreateOrderDto
{
    public decimal TotalTrx { get; set; }
    public decimal TotalUsdt { get; set; }
    public string Address { get; set; } = string.Empty; // <-- Новое поле
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal PriceTrx { get; set; }
}