namespace Restaurant.Api.Contracts.Reservations;

public sealed record ReservationConfirmationResponse(Guid ReservationId, string Status);
