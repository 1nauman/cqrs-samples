using System.Text.Json;

using ECommerce.Domain;
using ECommerce.Infrastructure;

using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Orders;

[ApiController]
[Route("api/orders")]
public class OrderController : ControllerBase
{
    private readonly WriteDbContext _context;

    public OrderController(WriteDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderRequest request)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            CreatedAt = DateTime.UtcNow,
            Items = request.Items.Select(o => new OrderItem
            {
                Id = Guid.NewGuid(), ProductId = o.ProductId, Quantity = o.Quantity, UnitPrice = o.UnitPrice
            }).ToList()
        };

        order.Total = order.Items.Sum(o => o.Quantity * o.UnitPrice);

        var evt = new
        {
            OrderId = order.Id,
            CustomerId = order.CustomerId,
            CreatedAt = order.CreatedAt,
            Total = order.Total,
            Items = order.Items.Select(o => new
            {
                ProductId = o.ProductId, Quantity = o.Quantity, UnitPrice = o.UnitPrice
            }).ToArray()
        };

        var outboxMsg = new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = "OrderPlaced",
            Payload = JsonSerializer.Serialize(evt),
            OccurredAt = DateTime.UtcNow,
            Processed = false
        };

        // Write both in a single txn
        await using var txn = await _context.Database.BeginTransactionAsync();
        _context.Orders.Add(order);
        _context.OutboxMessages.Add(outboxMsg);
        await _context.SaveChangesAsync();
        await txn.CommitAsync();

        return CreatedAtAction(nameof(GetOrderSummary), new { id = order.Id }, new { order.Id });
    }

    [HttpGet("{id}/summary")]
    public async Task<IActionResult> GetOrderSummary(Guid id, [FromServices] ReadDbContext readDbContext)
    {
        var summary = await readDbContext.OrderSummaries.FindAsync(id);
        if (summary == null)
        {
            return NotFound();
        }

        return Ok(summary);
    }
}

public record PlaceOrderRequest(Guid CustomerId, OrderedItem[] Items);

public record OrderedItem(Guid ProductId, int Quantity, decimal UnitPrice);