namespace Restaurant.Domain.Entities;

public sealed class StockItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RestaurantId { get; set; }
    public required string IngredientName { get; set; }
    public decimal OnHandQty { get; set; }
    public decimal ReorderLevel { get; set; }
    public required string Unit { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
