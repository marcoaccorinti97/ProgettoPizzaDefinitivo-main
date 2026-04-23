namespace Restaurant.Api.Contracts.Inventory;

public sealed record InventoryDailyUsageResponse(
    Guid StockItemId,
    string IngredientName,
    string Unit,
    decimal ExpectedUsage,
    decimal CurrentOnHand,
    decimal ReorderLevel,
    bool IsLowStock);
