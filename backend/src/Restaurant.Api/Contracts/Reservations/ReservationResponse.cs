namespace Restaurant.Api.Contracts.Reservations;

public sealed record ReservationResponse(
    Guid ReservationId,
    string Status,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc,
    string CustomerEmail,
    int PartySize);
