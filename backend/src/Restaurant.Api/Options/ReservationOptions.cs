namespace Restaurant.Api.Options;

public sealed class ReservationOptions
{
    public const string SectionName = "Reservations";

    public int MaxSeatsPerSlot { get; init; } = 40;
    public int DefaultDurationMinutes { get; init; } = 120;
    public int ConfirmationWindowMinutes { get; init; } = 30;
}
