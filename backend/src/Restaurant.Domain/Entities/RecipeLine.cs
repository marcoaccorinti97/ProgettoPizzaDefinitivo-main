namespace Restaurant.Domain.Entities;

public sealed class RecipeLine
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RestaurantId { get; set; }
    public Guid MenuItemId { get; set; }
    public Guid StockItemId { get; set; }
    public decimal QuantityPerPortion { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}