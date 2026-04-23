using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;
using Restaurant.Domain.Services;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories;

public sealed class EfReportingRepository : IReportingRepository
{
    private readonly AppDbContext _dbContext;

    public EfReportingRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ReportingDailyKpis> GetDailyKpisAsync(Guid restaurantId, DateTime dayUtc, CancellationToken cancellationToken = default)
    {
        var dayStart = DateTime.SpecifyKind(dayUtc.Date, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);

        var reservationsQuery = _dbContext.Reservations
            .AsNoTracking()
            .Where(x => x.RestaurantId == restaurantId)
            .Where(x => x.CreatedAtUtc >= dayStart && x.CreatedAtUtc < dayEnd);

        var reservationsTotal = await reservationsQuery.CountAsync(cancellationToken);
        var reservationsConfirmed = await reservationsQuery.CountAsync(x => x.Status == ReservationStatus.Confirmed, cancellationToken);
        var reservationsCancelled = await reservationsQuery.CountAsync(x => x.Status == ReservationStatus.Cancelled, cancellationToken);

        var kitchenTicketsCompleted = await _dbContext.KitchenTickets
            .AsNoTracking()
            .Where(x => x.RestaurantId == restaurantId)
            .Where(x => x.Status == KitchenTicketStatus.Completed)
            .Where(x => x.UpdatedAtUtc >= dayStart && x.UpdatedAtUtc < dayEnd)
            .CountAsync(cancellationToken);

        var menuItemsQuery = _dbContext.MenuItems
            .AsNoTracking()
            .Where(x => x.RestaurantId == restaurantId);

        var menuItemsTotal = await menuItemsQuery.CountAsync(cancellationToken);
        var menuItemsAvailable = await menuItemsQuery.CountAsync(x => x.IsAvailable, cancellationToken);

        var stockItemsLowStock = await _dbContext.StockItems
            .AsNoTracking()
            .Where(x => x.RestaurantId == restaurantId)
            .Where(x => x.OnHandQty <= x.ReorderLevel)
            .CountAsync(cancellationToken);

        return new ReportingDailyKpis(
            dayStart,
            reservationsTotal,
            reservationsConfirmed,
            reservationsCancelled,
            kitchenTicketsCompleted,
            menuItemsTotal,
            menuItemsAvailable,
            stockItemsLowStock);
    }
}
