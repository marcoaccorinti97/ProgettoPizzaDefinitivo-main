namespace Restaurant.Api.Contracts.Reporting;

public sealed record DailyKpiResponse(
    DateTime ReportDateUtc,
    int ReservationsTotal,
    int ReservationsConfirmed,
    int ReservationsCancelled,
    int KitchenTicketsCompleted,
    int MenuItemsTotal,
    int MenuItemsAvailable,
    int StockItemsLowStock);
