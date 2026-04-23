using Restaurant.Domain.Entities;

namespace Restaurant.Domain.Repositories;

public interface IReservationRepository
{
    Task<int> GetOverlappingActiveSeatUsageAsync(Guid restaurantId, DateTime startTimeUtc, DateTime endTimeUtc, CancellationToken cancellationToken = default);
    Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default);
    Task<Reservation?> GetByConfirmationTokenAsync(Guid token, CancellationToken cancellationToken = default);
    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Reservation>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<bool> ConfirmAsync(Guid reservationId, CancellationToken cancellationToken = default);
    Task<bool> CancelAsync(Guid reservationId, CancellationToken cancellationToken = default);
    Task<int> CancelExpiredPendingAsync(DateTime utcNow, CancellationToken cancellationToken = default);
}
