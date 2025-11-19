using System.Text.Json;

using ECommerce.Infrastructure;

using Microsoft.EntityFrameworkCore;

namespace ECommerce.Projector;

public class Worker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public Worker(IServiceProvider serviceProvider)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var writeContext = scope.ServiceProvider.GetRequiredService<WriteDbContext>();
                var readContext = scope.ServiceProvider.GetRequiredService<ReadDbContext>();

                var msgs = await writeContext.OutboxMessages
                    .Where(o => !o.Processed && o.Type == "OrderPlaced")
                    .OrderBy(o => o.OccurredAt)
                    .Take(20).ToArrayAsync(stoppingToken);

                foreach (var msg in msgs)
                {
                    var payload = JsonSerializer.Deserialize<OrderPlacedPayload>(msg.Payload)!;

                    var existing = await readContext.OrderSummaries.FindAsync(payload.OrderId, stoppingToken);
                    if (existing == null)
                    {
                        var summary = new OrderSummary
                        {
                            Id = payload.OrderId,
                            CustomerId = payload.CustomerId,
                            CreatedAt = payload.CreatedAt,
                            Total = payload.Total,
                            ItemsCount = payload.Items.Length
                        };
                        readContext.OrderSummaries.Add(summary);
                        await readContext.SaveChangesAsync(stoppingToken);
                    }

                    msg.Processed = true;
                    writeContext.OutboxMessages.Update(msg);
                    await writeContext.SaveChangesAsync(stoppingToken);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            //await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
        }
    }
}

public class OrderPlacedPayload
{
    public Guid OrderId { get; set; }

    public Guid CustomerId { get; set; }

    public DateTime CreatedAt { get; set; }

    public decimal Total { get; set; }

    public OrderLine[] Items { get; set; } = [];
}

public class OrderLine
{
    public Guid ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}