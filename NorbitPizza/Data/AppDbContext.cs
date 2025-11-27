using Microsoft.EntityFrameworkCore;
using NorbitPizza.Models;

namespace NorbitPizza.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Pizza> Pizzas => Set<Pizza>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pizza>().HasData(
            new Pizza { Id = 1, Name = "Маргарита", Description = "Томатный соус, моцарелла, базилик", PriceTrx = 28m, PriceUsdt = 6.72m, Category = "veg", Size = "30", ImageUrl = "/assets/margarita.jpg", IsSpicy = false },
            new Pizza { Id = 2, Name = "Пепперони", Description = "Острая пепперони, томатный соус", PriceTrx = 38m, PriceUsdt = 9.12m, Category = "meat", Size = "40", ImageUrl = "/assets/peperoni.jpg", IsSpicy = true },
            new Pizza { Id = 3, Name = "4 Сыра", Description = "Моцарелла, дор-блю, пармезан, чеддер", PriceTrx = 42m, PriceUsdt = 10.08m, Category = "veg", Size = "30", ImageUrl = "/assets/4cheese.jpeg", IsSpicy = false },
            new Pizza { Id = 4, Name = "Дьявольская", Description = "Халапеньо, чоризо, острый соус", PriceTrx = 45m, PriceUsdt = 10.80m, Category = "meat,spicy", Size = "40", ImageUrl = "/assets/veryhot.jpg", IsSpicy = true },
            new Pizza { Id = 5, Name = "Гавайская", Description = "Курица, ананасы — спорно, но вкусно", PriceTrx = 40m, PriceUsdt = 9.60m, Category = "meat", Size = "40", ImageUrl = "https://i.ibb.co.com/8r5k5kR/p5.jpg", IsSpicy = false },
            new Pizza { Id = 6, Name = "Norbit Специальная", Description = "Всё и сразу + секретный инопланетный соус", PriceTrx = 66m, PriceUsdt = 15.84m, Category = "meat,spicy", Size = "40", ImageUrl = "https://i.ibb.co.com/0qW0q0W/p6.jpg", IsSpicy = true }
        );
    }
}