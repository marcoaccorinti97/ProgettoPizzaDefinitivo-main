using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Api.Contracts.Inventory;
using Restaurant.Api.Controllers;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;

namespace Restaurant.Api.Tests;

public class InventoryControllerTests
{
    [Fact]
    public async Task CreateStockItem_ReturnsBadRequest_WhenNameIsMissing()
    {
        var repository = new FakeInventoryRepository();
        var controller = new InventoryController(repository);

        var result = await controller.CreateStockItem(
            Guid.NewGuid(),
            new CreateStockItemRequest("  ", 10, 2, "kg"),
            CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequest.StatusCode);
    }

    [Fact]
    public async Task GetDailyUsage_ReturnsOk()
    {
        var repository = new FakeInventoryRepository();
        var controller = new InventoryController(repository);

        var restaurantId = Guid.NewGuid();
        await repository.AddAsync(new StockItem
        {
            RestaurantId = restaurantId,
            IngredientName = "Flour",
            OnHandQty = 20,
            ReorderLevel = 5,
            Unit = "kg"
        }, CancellationToken.None);

        var result = await controller.GetDailyUsage(restaurantId, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsAssignableFrom<IReadOnlyCollection<InventoryDailyUsageResponse>>(ok.Value);
        Assert.Single(payload);
    }

    [Fact]
    public async Task AdjustInventory_ReturnsNotFound_WhenStockItemMissing()
    {
        var repository = new FakeInventoryRepository();
        var controller = new InventoryController(repository);

        var result = await controller.AdjustInventory(
            Guid.NewGuid(),
            [new InventoryAdjustRequest(Guid.NewGuid(), 10)],
            CancellationToken.None);

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFound.StatusCode);
    }

    [Fact]
    public async Task AdjustInventory_ReturnsOk_WhenValidAdjustments()
    {
        var repository = new FakeInventoryRepository();
        var controller = new InventoryController(repository);

        var item = new StockItem
        {
            Id = Guid.NewGuid(),
            RestaurantId = Guid.NewGuid(),
            IngredientName = "Tomato",
            OnHandQty = 8,
            ReorderLevel = 3,
            Unit = "kg"
        };

        await repository.AddAsync(item, CancellationToken.None);

        var result = await controller.AdjustInventory(
            item.RestaurantId,
            [new InventoryAdjustRequest(item.Id, 2)],
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsAssignableFrom<IReadOnlyCollection<InventoryAdjustResultResponse>>(ok.Value);
        Assert.Single(payload);
        Assert.True(payload.First().IsLowStock);
    }

    private sealed class FakeInventoryRepository : IInventoryRepository
    {
        private readonly List<StockItem> _items = [];

        public Task<IReadOnlyCollection<StockItem>> GetByRestaurantAsync(Guid restaurantId, CancellationToken cancellationToken = default)
        {
            IReadOnlyCollection<StockItem> result = _items.Where(x => x.RestaurantId == restaurantId).ToArray();
            return Task.FromResult(result);
        }

        public Task<StockItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
        }

        public Task AddAsync(StockItem item, CancellationToken cancellationToken = default)
        {
            _items.Add(item);
            return Task.CompletedTask;
        }

        public Task<bool> UpdateOnHandAsync(Guid id, decimal newOnHandQty, CancellationToken cancellationToken = default)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item is null)
            {
                return Task.FromResult(false);
            }

            item.OnHandQty = newOnHandQty;
            item.UpdatedAtUtc = DateTime.UtcNow;
            return Task.FromResult(true);
        }

        public Task<IReadOnlyCollection<(StockItem Item, decimal ExpectedUsage)>> GetDailyUsageAsync(Guid restaurantId, DateTime dayUtc, CancellationToken cancellationToken = default)
        {
            IReadOnlyCollection<(StockItem Item, decimal ExpectedUsage)> result = _items
                .Where(x => x.RestaurantId == restaurantId)
                .Select(x => (x, 1.2m))
                .ToArray();

            return Task.FromResult(result);
        }
    }
}
