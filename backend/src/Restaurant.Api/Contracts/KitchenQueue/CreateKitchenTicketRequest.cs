namespace Restaurant.Api.Contracts.KitchenQueue;

public sealed record CreateKitchenTicketRequest(Guid? ReservationId, string Description);
