namespace Restaurant.Api.Contracts.Inventory;

public sealed record CreateStockItemRequest(string IngredientName, decimal OnHandQty, decimal ReorderLevel, string Unit);
