using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCComponentsApi.Data;
using PCComponentsApi.Models;

namespace PCComponentsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(List<OrderDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var userId = User.FindFirst("UserId")?.Value;
        
        if (User.IsInRole("admin"))
        {
            // Admin can see all orders
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    UserEmail = o.User != null ? o.User.Email : null,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    ShippedAt = o.ShippedAt,
                    DeliveredAt = o.DeliveredAt,
                    OrderItems = o.OrderItems.Select(oi => new OrderItemDto
                    {
                        Id = oi.Id,
                        ProductId = oi.ProductId,
                        ProductName = oi.Product != null ? oi.Product.Name : null,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice
                    }).ToList()
                })
                .ToListAsync();
            
            return Ok(orders);
        }
        else if (userId != null)
        {
            // Regular users can only see their own orders
            var userIdInt = int.Parse(userId);
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userIdInt)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    UserEmail = o.User != null ? o.User.Email : null,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    ShippedAt = o.ShippedAt,
                    DeliveredAt = o.DeliveredAt,
                    OrderItems = o.OrderItems.Select(oi => new OrderItemDto
                    {
                        Id = oi.Id,
                        ProductId = oi.ProductId,
                        ProductName = oi.Product != null ? oi.Product.Name : null,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice
                    }).ToList()
                })
                .ToListAsync();
            
            return Ok(orders);
        }
        
        return Unauthorized();
    }

    [HttpGet("{id}")]
    [Authorize]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = User.FindFirst("UserId")?.Value;
        
        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        
        if (order == null)
            return NotFound();
        
        // Check authorization
        if (!User.IsInRole("admin") && int.Parse(userId!) != order.UserId)
            return Unauthorized();
        
        var dto = new OrderDto
        {
            Id = order.Id,
            UserId = order.UserId,
            UserEmail = order.User?.Email,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            ShippedAt = order.ShippedAt,
            DeliveredAt = order.DeliveredAt,
            OrderItems = order.OrderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.Product != null ? oi.Product.Name : null,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            }).ToList()
        };
        
        return Ok(dto);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
    {
        var userId = User.FindFirst("UserId")?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();
        
        var userIdInt = int.Parse(userId);
        
        // Check if all products exist and have sufficient stock
        foreach (var item in request.Items)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product == null)
                return BadRequest(new { error = $"Product with ID {item.ProductId} not found" });
            
            if (product.StockQuantity < item.Quantity)
                return BadRequest(new { error = $"Insufficient stock for product {product.Name}" });
        }
        
        // Create order
        var order = new Order
        {
            UserId = userIdInt,
            OrderDate = DateTime.UtcNow,
            Status = "pending",
            TotalAmount = 0
        };
        
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        
        // Create order items and update total
        foreach (var item in request.Items)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = product!.Price
            };
            
            _context.OrderItems.Add(orderItem);
            
            // Update stock
            product.StockQuantity -= item.Quantity;
            order.TotalAmount += product.Price * item.Quantity;
        }
        
        await _context.SaveChangesAsync();
        
        var dto = new OrderDto
        {
            Id = order.Id,
            UserId = order.UserId,
            UserEmail = order.User?.Email,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            OrderItems = _context.OrderItems
                .Where(oi => oi.OrderId == order.Id)
                .Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product != null ? oi.Product.Name : null,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                }).ToList()
        };
        
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, dto);
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        var order = await _context.Orders.FindAsync(id);
        
        if (order == null)
            return NotFound();
        
        order.Status = request.Status;
        
        if (request.Status == "shipped")
            order.ShippedAt = DateTime.UtcNow;
        else if (request.Status == "delivered")
            order.DeliveredAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return Ok(new { message = "Order status updated successfully" });
    }
}
