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
            .CountAsync(cancellationToken);

        var stock = await _dbContext.StockItems
            .AsNoTracking()
            .Where(x => x.RestaurantId == restaurantId)
            .OrderBy(x => x.IngredientName)
            .ToArrayAsync(cancellationToken);

        return stock
            .Select(x => (x, Math.Round(completedTickets * 0.2m, 2)))
            .ToArray();
    }
}
