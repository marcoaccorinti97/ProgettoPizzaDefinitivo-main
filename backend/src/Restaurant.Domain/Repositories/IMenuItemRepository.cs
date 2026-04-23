using Restaurant.Domain.Entities;

namespace Restaurant.Domain.Repositories;

public interface IMenuItemRepository
{
    Task<IReadOnlyCollection<MenuItem>> GetAvailableByRestaurantAsync(Guid restaurantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<MenuItem>> GetAllByRestaurantAsync(Guid restaurantId, CancellationToken cancellationToken = default);
    Task<MenuItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(MenuItem item, CancellationToken cancellationToken = default);
    Task<bool> UpdateAvailabilityAsync(Guid id, bool isAvailable, CancellationToken cancellationToken = default);
}
