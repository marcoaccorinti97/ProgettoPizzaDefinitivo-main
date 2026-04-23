namespace Restaurant.Domain.Services;

public sealed record ReportingDailyKpis(
    DateTime ReportDateUtc,
    int ReservationsTotal,
    int ReservationsConfirmed,
    int ReservationsCancelled,
    int KitchenTicketsCompleted,
    int MenuItemsTotal,
    int MenuItemsAvailable,
    int StockItemsLowStock);
