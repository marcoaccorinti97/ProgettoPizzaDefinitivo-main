using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Infrastructure.Data;
using Restaurant.Infrastructure.Repositories;

namespace Restaurant.Api.Tests;

public class InventoryUsageRepositoryTests
{
    [Fact]
    public async Task GetDailyUsageAsync_UsesRecipeLines_WhenTicketMatchesMenuItem()
    {
        await using var dbContext = CreateContext();
        var restaurantId = Guid.NewGuid();

        var flour = new StockItem { Id = Guid.NewGuid(), RestaurantId = restaurantId, IngredientName = "Flour", OnHandQty = 20, ReorderLevel = 5, Unit = "kg" };
        var mozzarella = new StockItem { Id = Guid.NewGuid(), RestaurantId = restaurantId, IngredientName = "Mozzarella", OnHandQty = 10, ReorderLevel = 2, Unit = "kg" };
        var margherita = new MenuItem { Id = Guid.NewGuid(), RestaurantId = restaurantId, Name = "Margherita", Price = 8, IsAvailable = true };

        dbContext.StockItems.AddRange(flour, mozzarella);
        dbContext.MenuItems.Add(margherita);
        dbContext.RecipeLines.AddRange(
            new RecipeLine { RestaurantId = restaurantId, MenuItemId = margherita.Id, StockItemId = flour.Id, QuantityPerPortion = 0.30m },
            new RecipeLine { RestaurantId = restaurantId, MenuItemId = margherita.Id, StockItemId = mozzarella.Id, QuantityPerPortion = 0.10m });

        var now = DateTime.UtcNow;
        dbContext.KitchenTickets.AddRange(
            new KitchenTicket { RestaurantId = restaurantId, Description = "Pizza Margherita table 1", Status = KitchenTicketStatus.Completed, UpdatedAtUtc = now },
            new KitchenTicket { RestaurantId = restaurantId, Description = "Margherita takeaway", Status = KitchenTicketStatus.Completed, UpdatedAtUtc = now });

        await dbContext.SaveChangesAsync();

        var repository = new EfInventoryRepository(dbContext);
        var usage = await repository.GetDailyUsageAsync(restaurantId, now, CancellationToken.None);
        var byIngredient = usage.ToDictionary(x => x.Item.IngredientName, x => x.ExpectedUsage);

        Assert.Equal(0.60m, byIngredient["Flour"]);
        Assert.Equal(0.20m, byIngredient["Mozzarella"]);
    }

    [Fact]
    public async Task GetDailyUsageAsync_UsesFallback_WhenNoRecipeDataIsAvailable()
    {
        await using var dbContext = CreateContext();
        var restaurantId = Guid.NewGuid();

        dbContext.StockItems.Add(new StockItem
        {
            RestaurantId = restaurantId,
            IngredientName = "Tomato",
            OnHandQty = 12,
            ReorderLevel = 4,
            Unit = "kg"
        });

        var now = DateTime.UtcNow;
        dbContext.KitchenTickets.AddRange(
            new KitchenTicket { RestaurantId = restaurantId, Description = "generic ticket", Status = KitchenTicketStatus.Completed, UpdatedAtUtc = now },
            new KitchenTicket { RestaurantId = restaurantId, Description = "generic ticket 2", Status = KitchenTicketStatus.Completed, UpdatedAtUtc = now },
            new KitchenTicket { RestaurantId = restaurantId, Description = "generic ticket 3", Status = KitchenTicketStatus.Completed, UpdatedAtUtc = now });

        await dbContext.SaveChangesAsync();

        var repository = new EfInventoryRepository(dbContext);
        var usage = await repository.GetDailyUsageAsync(restaurantId, now, CancellationToken.None);

        Assert.Single(usage);
        Assert.Equal(0.60m, usage.First().ExpectedUsage);
    }

    [Fact]
    public async Task GetDailyUsageAsync_UsesFallbackPerStockItem_WhenRecipeLineForIngredientIsMissing()
    {
        await using var dbContext = CreateContext();
        var restaurantId = Guid.NewGuid();

        var flour = new StockItem { Id = Guid.NewGuid(), RestaurantId = restaurantId, IngredientName = "Flour", OnHandQty = 20, ReorderLevel = 5, Unit = "kg" };
        var yeast = new StockItem { Id = Guid.NewGuid(), RestaurantId = restaurantId, IngredientName = "Yeast", OnHandQty = 3, ReorderLevel = 1, Unit = "kg" };
        var margherita = new MenuItem { Id = Guid.NewGuid(), RestaurantId = restaurantId, Name = "Margherita", Price = 8, IsAvailable = true };

        dbContext.StockItems.AddRange(flour, yeast);
        dbContext.MenuItems.Add(margherita);
        dbContext.RecipeLines.Add(new RecipeLine
        {
            RestaurantId = restaurantId,
            MenuItemId = margherita.Id,
            StockItemId = flour.Id,
            QuantityPerPortion = 0.50m
        });

        var now = DateTime.UtcNow;
        dbContext.KitchenTickets.Add(new KitchenTicket
        {
            RestaurantId = restaurantId,
            Description = "Margherita",
            Status = KitchenTicketStatus.Completed,
            UpdatedAtUtc = now
        });

        await dbContext.SaveChangesAsync();

        var repository = new EfInventoryRepository(dbContext);
        var usage = await repository.GetDailyUsageAsync(restaurantId, now, CancellationToken.None);
        var byIngredient = usage.ToDictionary(x => x.Item.IngredientName, x => x.ExpectedUsage);

        Assert.Equal(0.50m, byIngredient["Flour"]);
        Assert.Equal(0.20m, byIngredient["Yeast"]);
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"inventory-usage-{Guid.NewGuid()}")
            .Options;

        return new AppDbContext(options);
    }
}