using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;

namespace Restaurant.Domain.Repositories;

public interface IKitchenTicketRepository
{
    Task<IReadOnlyCollection<KitchenTicket>> GetQueueAsync(Guid restaurantId, CancellationToken cancellationToken = default);
    Task<KitchenTicket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(KitchenTicket ticket, CancellationToken cancellationToken = default);
    Task<bool> UpdateStatusAsync(Guid id, KitchenTicketStatus status, CancellationToken cancellationToken = default);
}
