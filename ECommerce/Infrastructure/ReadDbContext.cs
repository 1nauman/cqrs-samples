using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure;

public class ReadDbContext(DbContextOptions<ReadDbContext> options) : DbContext(options)
{
    public DbSet<OrderSummary> OrderSummaries => Set<OrderSummary>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderSummary>(builder =>
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Total).HasPrecision(18, 2);
        });
    }
}