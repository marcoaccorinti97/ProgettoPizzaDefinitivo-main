namespace Restaurant.Api.Contracts.Inventory;

public sealed record InventoryAdjustResultResponse(Guid StockItemId, decimal NewOnHandQty, bool IsLowStock);
