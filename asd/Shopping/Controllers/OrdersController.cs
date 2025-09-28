using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shopping.ApplicationDataBaseContext;
using Shopping.DTO.OrderDto;
using Shopping.Models;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[Authorize] // JWT required
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult> CreateOrder(CreateOrder dto)
    {
        var customerIdClaim = User.FindFirst("CustomerId")?.Value;
        if (customerIdClaim == null)
            return Unauthorized("CustomerId not found in token");

        int customerId = int.Parse(customerIdClaim);

        var products = await _context.Products
            .Where(p => dto.ProductId.Contains(p.Id))
            .ToListAsync();

        if (products.Count != dto.ProductId.Count)
            return BadRequest("Some ProductIds are invalid");

        var order = new Order
        {
            CustomerId = customerId,
            OrderDate = DateTime.Now,             
            Products = products,
            TotalAmount = products.Sum(p => p.Price) 
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        
        return Ok(new
        {
            order.Id,
            order.CustomerId,
            order.OrderDate,
            order.TotalAmount,
            Products = products.Select(p => new { p.Id, p.Name, p.Price })
        });
    }

    [HttpGet]
    public async Task<ActionResult> GetMyOrders()
    {
        var customerIdClaim = User.FindFirst("CustomerId")?.Value;
        if (customerIdClaim == null)
            return Unauthorized();

        int customerId = int.Parse(customerIdClaim);

        var orders = await _context.Orders
            .Where(o => o.CustomerId == customerId)
            .Include(o => o.Products)
            .Select(o => new
            {
                o.Id,
                o.OrderDate,
                o.TotalAmount,
                Products = o.Products.Select(p => new { p.Id, p.Name, p.Price })
            })
            .ToListAsync();

        return Ok(orders);
    }
}

public class CreateOrderDto
{
}