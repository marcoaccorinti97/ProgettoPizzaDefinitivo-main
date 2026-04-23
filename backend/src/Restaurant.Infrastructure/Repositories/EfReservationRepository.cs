using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories;

public sealed class EfReservationRepository : IReservationRepository
{
    private readonly AppDbContext _dbContext;

    public EfReservationRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> GetOverlappingActiveSeatUsageAsync(Guid restaurantId, DateTime startTimeUtc, DateTime endTimeUtc, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations
            .Where(x => x.RestaurantId == restaurantId)
            .Where(x => x.Status == ReservationStatus.PendingConfirmation || x.Status == ReservationStatus.Confirmed)
            .Where(x => x.StartTimeUtc < endTimeUtc && x.EndTimeUtc > startTimeUtc)
            .SumAsync(x => x.PartySize, cancellationToken);
    }

    public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        _dbContext.Reservations.Add(reservation);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Reservation?> GetByConfirmationTokenAsync(Guid token, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations
            .FirstOrDefaultAsync(x => x.ConfirmationToken == token, cancellationToken);
    }

    public async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Reservation>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations
            .AsNoTracking()
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.StartTimeUtc)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<bool> ConfirmAsync(Guid reservationId, CancellationToken cancellationToken = default)
    {
        var reservation = await _dbContext.Reservations.FirstOrDefaultAsync(x => x.Id == reservationId, cancellationToken);
        if (reservation is null)
        {
            return false;
        }

        if (reservation.Status == ReservationStatus.Confirmed)
        {
            return true;
        }

        reservation.Status = ReservationStatus.Confirmed;
        reservation.ConfirmationToken = null;
        reservation.ConfirmationTokenExpiresAtUtc = null;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> CancelAsync(Guid reservationId, CancellationToken cancellationToken = default)
    {
        var reservation = await _dbContext.Reservations.FirstOrDefaultAsync(x => x.Id == reservationId, cancellationToken);
        if (reservation is null)
        {
            return false;
        }

        reservation.Status = ReservationStatus.Cancelled;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<int> CancelExpiredPendingAsync(DateTime utcNow, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations
            .Where(x => x.Status == ReservationStatus.PendingConfirmation)
            .Where(x => x.ConfirmationTokenExpiresAtUtc != null && x.ConfirmationTokenExpiresAtUtc <= utcNow)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(x => x.Status, ReservationStatus.Cancelled),
                cancellationToken);
    }
}
