using NorbitPizza.Data;
using NorbitPizza.Models; // Добавьте этот using
using Microsoft.EntityFrameworkCore; // <-- Добавьте эту строку

var builder = WebApplication.CreateBuilder(args);

// ВАЖНО: эти две строчки должны быть!
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=NorbitPizza.db"));

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate(); 

   
    var expectedPizzas = new List<Pizza>
    {
        new Pizza { Id = 1, Name = "Маргарита", Description = "Томатный соус, моцарелла, базилик", PriceTrx = 28m, PriceUsdt = 6.72m, Category = "veg", Size = "30", ImageUrl = "/assets/margarita.jpg", IsSpicy = false },
        new Pizza { Id = 2, Name = "Пепперони", Description = "Острая пепперони, томатный соус", PriceTrx = 38m, PriceUsdt = 9.12m, Category = "meat", Size = "40", ImageUrl = "/assets/peperoni.jpg", IsSpicy = true },
        new Pizza { Id = 3, Name = "4 Сыра", Description = "Моцарелла, дор-блю, пармезан, чеддер", PriceTrx = 42m, PriceUsdt = 10.08m, Category = "veg", Size = "30", ImageUrl = "/assets/4cheese.jpeg", IsSpicy = false },
                   new Pizza { Id = 4, Name = "Дьявольская", Description = "Халапеньо, чоризо, острый соус", PriceTrx = 45m, PriceUsdt = 10.80m, Category = "meat,spicy", Size = "40", ImageUrl = "/assets/veryhot.jpg", IsSpicy = true },
        new Pizza { Id = 5, Name = "Гавайская", Description = "Курица, ананасы — спорно, но вкусно", PriceTrx = 40m, PriceUsdt = 9.60m, Category = "meat", Size = "40", ImageUrl = "/assets/gavai.jpg", IsSpicy = false },
        new Pizza { Id = 6, Name = "Norbit Специальная", Description = "Всё и сразу + секретный инопланетный соус", PriceTrx = 66m, PriceUsdt = 15.84m, Category = "meat,spicy", Size = "40", ImageUrl = "/assets/special.jpg", IsSpicy = true }
    };

    bool updateNeeded = false;

    foreach (var expectedPizza in expectedPizzas)
    {
        var existingPizza = db.Pizzas.FirstOrDefault(p => p.Id == expectedPizza.Id);
        if (existingPizza != null)
        {
         
            if (existingPizza.ImageUrl != expectedPizza.ImageUrl ||
                existingPizza.Name != expectedPizza.Name ||
                existingPizza.Description != expectedPizza.Description ||
                existingPizza.PriceTrx != expectedPizza.PriceTrx ||
                existingPizza.PriceUsdt != expectedPizza.PriceUsdt ||
                existingPizza.Category != expectedPizza.Category ||
                existingPizza.Size != expectedPizza.Size ||
                existingPizza.IsSpicy != expectedPizza.IsSpicy)
            {
                
                existingPizza.Name = expectedPizza.Name;
                existingPizza.Description = expectedPizza.Description;
                existingPizza.PriceTrx = expectedPizza.PriceTrx;
                existingPizza.PriceUsdt = expectedPizza.PriceUsdt;
                existingPizza.Category = expectedPizza.Category;
                existingPizza.Size = expectedPizza.Size;
                existingPizza.ImageUrl = expectedPizza.ImageUrl; 
                existingPizza.IsSpicy = expectedPizza.IsSpicy;
                updateNeeded = true;
            }
        }
        else
        {
            
            db.Pizzas.Add(expectedPizza);
            updateNeeded = true;
        }
    }

    if (updateNeeded)
    {
        db.SaveChanges();
        Console.WriteLine("Данные пиццы обновлены.");
    }
    else
    {
        Console.WriteLine("Данные пиццы не изменились.");
    }
   
}


app.UseStaticFiles();
app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();