using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Api.Contracts.Inventory;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;

namespace Restaurant.Api.Controllers;

[ApiController]
public sealed class InventoryController : ControllerBase
{
    private readonly IInventoryRepository _inventory;

    public InventoryController(IInventoryRepository inventory)
    {
        _inventory = inventory;
    }

    [HttpPost("api/restaurants/{restaurantId:guid}/inventory/items")]
    [Authorize(Roles = "Kitchen,SuperAdmin")]
    public async Task<ActionResult> CreateStockItem(
        Guid restaurantId,
        [FromBody] CreateStockItemRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.IngredientName) || string.IsNullOrWhiteSpace(request.Unit))
        {
            return BadRequest(new { message = "IngredientName and Unit are required." });
        }

        if (request.OnHandQty < 0 || request.ReorderLevel < 0)
        {
            return BadRequest(new { message = "Quantities must be non-negative." });
        }

        var item = new StockItem
        {
            RestaurantId = restaurantId,
            IngredientName = request.IngredientName.Trim(),
            OnHandQty = request.OnHandQty,
            ReorderLevel = request.ReorderLevel,
            Unit = request.Unit.Trim()
        };

        await _inventory.AddAsync(item, cancellationToken);
        return CreatedAtAction(nameof(GetDailyUsage), new { restaurantId }, new { item.Id });
    }

    [HttpGet("api/restaurants/{restaurantId:guid}/inventory/daily-usage")]
    [Authorize(Roles = "Kitchen,SuperAdmin")]
    public async Task<ActionResult<IReadOnlyCollection<InventoryDailyUsageResponse>>> GetDailyUsage(
        Guid restaurantId,
        CancellationToken cancellationToken)
    {
        var usage = await _inventory.GetDailyUsageAsync(restaurantId, DateTime.UtcNow, cancellationToken);
        var response = usage
            .Select(x => new InventoryDailyUsageResponse(
                x.Item.Id,
                x.Item.IngredientName,
                x.Item.Unit,
                x.ExpectedUsage,
                x.Item.OnHandQty,
                x.Item.ReorderLevel,
                x.Item.OnHandQty <= x.Item.ReorderLevel))
            .ToArray();

        return Ok(response);
    }

    [HttpPost("api/restaurants/{restaurantId:guid}/inventory/adjust")]
    [Authorize(Roles = "Kitchen,SuperAdmin")]
    public async Task<ActionResult<IReadOnlyCollection<InventoryAdjustResultResponse>>> AdjustInventory(
        Guid restaurantId,
        [FromBody] IReadOnlyCollection<InventoryAdjustRequest> adjustments,
        CancellationToken cancellationToken)
    {
        if (adjustments.Count == 0)
        {
            return BadRequest(new { message = "At least one adjustment is required." });
        }

        var results = new List<InventoryAdjustResultResponse>(adjustments.Count);

        foreach (var adjustment in adjustments)
        {
            if (adjustment.NewOnHandQty < 0)
            {
                return BadRequest(new { message = "NewOnHandQty must be non-negative." });
            }

            var updated = await _inventory.UpdateOnHandAsync(adjustment.StockItemId, adjustment.NewOnHandQty, cancellationToken);
            if (!updated)
            {
                return NotFound(new { message = $"Stock item {adjustment.StockItemId} not found." });
            }

            var item = await _inventory.GetByIdAsync(adjustment.StockItemId, cancellationToken);
            if (item is null)
            {
                return NotFound(new { message = $"Stock item {adjustment.StockItemId} not found after update." });
            }

            results.Add(new InventoryAdjustResultResponse(item.Id, item.OnHandQty, item.OnHandQty <= item.ReorderLevel));
        }

        return Ok(results);
    }
}
