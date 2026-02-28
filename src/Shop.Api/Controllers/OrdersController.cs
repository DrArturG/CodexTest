using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Data;
using Shop.Api.DTOs;
using Shop.Api.Models;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(ShopDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0)
            return BadRequest("Корзина пуста.");

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await db.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        var order = new Order
        {
            CustomerName = request.CustomerName,
            Email = request.Email
        };

        foreach (var item in request.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
                return BadRequest($"Товар с id={item.ProductId} не найден.");

            if (item.Quantity <= 0)
                return BadRequest("Количество должно быть больше нуля.");

            if (product.Stock < item.Quantity)
                return BadRequest($"Недостаточно товара '{product.Name}' на складе.");

            product.Stock -= item.Quantity;

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });
        }

        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, new
        {
            order.Id,
            order.CustomerName,
            order.Email,
            order.CreatedAtUtc,
            order.Total,
            Items = order.Items.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice })
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order is null)
            return NotFound();

        return Ok(new
        {
            order.Id,
            order.CustomerName,
            order.Email,
            order.Total,
            order.CreatedAtUtc,
            Items = order.Items.Select(i => new
            {
                i.ProductId,
                Product = i.Product!.Name,
                i.Quantity,
                i.UnitPrice
            })
        });
    }
}
