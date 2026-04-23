namespace Restaurant.Api.Contracts.Reservations;

public sealed record CreateReservationRequest(
    int PartySize,
    DateTime StartTimeUtc,
    int? DurationMinutes,
    string? CustomerEmail);
