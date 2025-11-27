using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using NorbitPizza.Data;
using NorbitPizza.DTOs;
using NorbitPizza.Models;

namespace NorbitPizza.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrderController(AppDbContext db) => _db = db;

  
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateOrderDto dto)
    {
        var order = new Order
        {
            TotalTrx = dto.TotalTrx,
            TotalUsdt = dto.TotalUsdt,
           
            Items = dto.Items.Select(i => new OrderItem
            {
                PizzaId = i.Id,
                PizzaName = i.Name,
                PriceTrx = i.PriceTrx,
                Address = dto.Address // 
            }).ToList()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return Ok(new { order.Id, message = "Заказ сохранён!" });
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var orders = await _db.Orders
            .Include(o => o.Items) 
            .OrderByDescending(o => o.CreatedAt) 
            .ToListAsync();

        return Ok(orders);
    }

    
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto statusDto)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound(new { message = "Заказ не найден." });
        }

       

        order.Status = statusDto.Status;
        await _db.SaveChangesAsync();

        return Ok(new { message = "Статус обновлён.", order });
    }

   
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound(new { message = "Заказ не найден." });
        }

        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Заказ удалён." });
    }
}


public class UpdateOrderStatusDto
{
    public string Status { get; set; } = string.Empty;
}