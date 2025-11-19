namespace ECommerce.Infrastructure;

public class OrderSummary
{
    public Guid Id { get; set; }
    
    public Guid CustomerId { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public decimal Total { get; set; }
    
    public int ItemsCount { get; set; }
}