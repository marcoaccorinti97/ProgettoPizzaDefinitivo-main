namespace Restaurant.Api.Contracts.Inventory;

public sealed record InventoryAdjustRequest(Guid StockItemId, decimal NewOnHandQty);
