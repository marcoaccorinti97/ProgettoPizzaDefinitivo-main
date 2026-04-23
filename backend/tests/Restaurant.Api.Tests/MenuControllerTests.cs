using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Api.Contracts.Menu;
using Restaurant.Api.Controllers;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;

namespace Restaurant.Api.Tests;

public class MenuControllerTests
{
    [Fact]
    public async Task GetPublicMenu_ReturnsOnlyAvailableItems()
    {
        var repository = new FakeMenuItemRepository();
        var restaurantId = Guid.NewGuid();

        await repository.AddAsync(new MenuItem { RestaurantId = restaurantId, Name = "Pizza", Price = 10, IsAvailable = true }, CancellationToken.None);
        await repository.AddAsync(new MenuItem { RestaurantId = restaurantId, Name = "Pasta", Price = 11, IsAvailable = false }, CancellationToken.None);

        var controller = new MenuController(repository);
        var result = await controller.GetPublicMenu(restaurantId, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsAssignableFrom<IReadOnlyCollection<MenuItemResponse>>(ok.Value);
        Assert.Single(payload);
        Assert.Equal("Pizza", payload.First().Name);
    }

    [Fact]
    public async Task CreateMenuItem_ReturnsBadRequest_WhenPriceIsInvalid()
    {
        var repository = new FakeMenuItemRepository();
        var controller = new MenuController(repository);

        var result = await controller.CreateMenuItem(
            Guid.NewGuid(),
            new CreateMenuItemRequest("Water", 0),
            CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequest.StatusCode);
    }

    [Fact]
    public async Task UpdateAvailability_ReturnsNotFound_WhenItemMissing()
    {
        var repository = new FakeMenuItemRepository();
        var controller = new MenuController(repository);

        var result = await controller.UpdateAvailability(
            Guid.NewGuid(),
            new UpdateMenuAvailabilityRequest(false),
            CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateAvailability_ReturnsOk_WhenItemExists()
    {
        var repository = new FakeMenuItemRepository();
        var controller = new MenuController(repository);

        var item = new MenuItem
        {
            Id = Guid.NewGuid(),
            RestaurantId = Guid.NewGuid(),
            Name = "Risotto",
            Price = 13,
            IsAvailable = true
        };

        await repository.AddAsync(item, CancellationToken.None);

        var result = await controller.UpdateAvailability(
            item.Id,
            new UpdateMenuAvailabilityRequest(false),
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, ok.StatusCode);

        var updated = await repository.GetByIdAsync(item.Id, CancellationToken.None);
        Assert.NotNull(updated);
        Assert.False(updated!.IsAvailable);
    }

    private sealed class FakeMenuItemRepository : IMenuItemRepository
    {
        private readonly List<MenuItem> _items = [];

        public Task<IReadOnlyCollection<MenuItem>> GetAvailableByRestaurantAsync(Guid restaurantId, CancellationToken cancellationToken = default)
        {
            IReadOnlyCollection<MenuItem> items = _items
                .Where(x => x.RestaurantId == restaurantId && x.IsAvailable)
                .OrderBy(x => x.Name)
                .ToArray();

            return Task.FromResult(items);
        }

        public Task<IReadOnlyCollection<MenuItem>> GetAllByRestaurantAsync(Guid restaurantId, CancellationToken cancellationToken = default)
        {
            IReadOnlyCollection<MenuItem> items = _items
                .Where(x => x.RestaurantId == restaurantId)
                .OrderBy(x => x.Name)
                .ToArray();

            return Task.FromResult(items);
        }

        public Task<MenuItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
        }

        public Task AddAsync(MenuItem item, CancellationToken cancellationToken = default)
        {
            _items.Add(item);
            return Task.CompletedTask;
        }

        public Task<bool> UpdateAvailabilityAsync(Guid id, bool isAvailable, CancellationToken cancellationToken = default)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item is null)
            {
                return Task.FromResult(false);
            }

            item.IsAvailable = isAvailable;
            item.UpdatedAtUtc = DateTime.UtcNow;
            return Task.FromResult(true);
        }
    }
}
