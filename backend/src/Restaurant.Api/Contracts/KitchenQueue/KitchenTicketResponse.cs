namespace Restaurant.Api.Contracts.KitchenQueue;

public sealed record KitchenTicketResponse(
    Guid Id,
    Guid RestaurantId,
    Guid? ReservationId,
    string Description,
    string Status,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    DateTime? CompletedAtUtc);
