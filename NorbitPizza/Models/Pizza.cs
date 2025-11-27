namespace NorbitPizza.Models;

public class Pizza
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PriceTrx { get; set; }
    public decimal PriceUsdt { get; set; }
    public string Category { get; set; } = string.Empty; // meat, veg, spicy
    public string Size { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsSpicy { get; set; }
}