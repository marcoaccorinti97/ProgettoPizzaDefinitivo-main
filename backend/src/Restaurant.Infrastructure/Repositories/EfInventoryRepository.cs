using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories;

public sealed class EfInventoryRepository : IInventoryRepository
{
    private readonly AppDbContext _dbContext;

    public EfInventoryRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<StockItem>> GetByRestaurantAsync(Guid restaurantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StockItems
            .AsNoTracking()
            .Where(x => x.RestaurantId == restaurantId)
            .OrderBy(x => x.IngredientName)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<StockItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StockItems.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddAsync(StockItem item, CancellationToken cancellationToken = default)
    {
        _dbContext.StockItems.Add(item);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateOnHandAsync(Guid id, decimal newOnHandQty, CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.StockItems.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (item is null)
        {
            return false;
        }

        item.OnHandQty = newOnHandQty;
        item.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyCollection<(StockItem Item, decimal ExpectedUsage)>> GetDailyUsageAsync(Guid restaurantId, DateTime dayUtc, CancellationToken cancellationToken = default)
    {
        var dayStart = DateTime.SpecifyKind(dayUtc.Date, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);

        var completedTickets = await _dbContext.KitchenTickets
            .AsNoTracking()
            .Where(x => x.RestaurantId == restaurantId)
            .Where(x => x.Status == KitchenTicketStatus.Completed)
            .Where(x => x.UpdatedAtUtc >= dayStart && x.UpdatedAtUtc < dayEnd)
            .Select(x => x.Description)
            .ToListAsync(cancellationToken);

        var completedTicketsCount = completedTickets.Count;

        var stock = await _dbContext.StockItems
            .AsNoTracking()
            .Where(x => x.RestaurantId == restaurantId)
            .OrderBy(x => x.IngredientName)
            .ToArrayAsync(cancellationToken);

        if (stock.Length == 0)
        {
            return Array.Empty<(StockItem Item, decimal ExpectedUsage)>();
        }

        var fallbackUsage = Math.Round(completedTicketsCount * 0.2m, 2);

        var menuItems = await _dbContext.MenuItems
            .AsNoTracking()
            .Where(x => x.RestaurantId == restaurantId)
            .Select(x => new { x.Id, x.Name })
            .ToListAsync(cancellationToken);

        if (menuItems.Count == 0)
        {
            return stock
                .Select(x => (x, fallbackUsage))
                .ToArray();
        }

        var completedCountsByMenuItem = new Dictionary<Guid, int>();
        foreach (var description in completedTickets)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                continue;
            }

            var match = menuItems
                .Where(x => description.Contains(x.Name, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.Name.Length)
                .FirstOrDefault();

            if (match is null)
            {
                continue;
            }

            completedCountsByMenuItem[match.Id] = completedCountsByMenuItem.TryGetValue(match.Id, out var current)
                ? current + 1
                : 1;
        }

        if (completedCountsByMenuItem.Count == 0)
        {
            return stock
                .Select(x => (x, fallbackUsage))
                .ToArray();
        }

        var recipeLines = await _dbContext.RecipeLines
            .AsNoTracking()
            .Where(x => x.RestaurantId == restaurantId)
            .Where(x => completedCountsByMenuItem.Keys.Contains(x.MenuItemId))
            .ToListAsync(cancellationToken);

        if (recipeLines.Count == 0)
        {
            return stock
                .Select(x => (x, fallbackUsage))
                .ToArray();
        }

        var usageByStockItem = recipeLines
            .GroupBy(x => x.StockItemId)
            .ToDictionary(
                group => group.Key,
                group => Math.Round(group.Sum(line =>
                    line.QuantityPerPortion * completedCountsByMenuItem.GetValueOrDefault(line.MenuItemId, 0)), 2));

        return stock
            .Select(x => (x, usageByStockItem.GetValueOrDefault(x.Id, fallbackUsage)))
            .ToArray();
    }
}
