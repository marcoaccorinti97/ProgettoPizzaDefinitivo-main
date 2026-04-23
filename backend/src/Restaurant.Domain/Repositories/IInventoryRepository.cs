using Restaurant.Domain.Entities;

namespace Restaurant.Domain.Repositories;

public interface IInventoryRepository
{
    Task<IReadOnlyCollection<StockItem>> GetByRestaurantAsync(Guid restaurantId, CancellationToken cancellationToken = default);
    Task<StockItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(StockItem item, CancellationToken cancellationToken = default);
    Task<bool> UpdateOnHandAsync(Guid id, decimal newOnHandQty, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<(StockItem Item, decimal ExpectedUsage)>> GetDailyUsageAsync(Guid restaurantId, DateTime dayUtc, CancellationToken cancellationToken = default);
}
