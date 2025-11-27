using Microsoft.AspNetCore.Mvc;
using NorbitPizza.Data;

namespace NorbitPizza.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuController : ControllerBase
{
    private readonly AppDbContext _db;

    public MenuController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var pizzas = _db.Pizzas.ToList();
        return Ok(pizzas);
    }
}