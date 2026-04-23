using Restaurant.Domain.Enums;

namespace Restaurant.Domain.Entities;

public sealed class Reservation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RestaurantId { get; set; }
    public Guid? CustomerId { get; set; }
    public required string CustomerEmail { get; set; }
    public int PartySize { get; set; }
    public DateTime StartTimeUtc { get; set; }
    public DateTime EndTimeUtc { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.PendingConfirmation;
    public Guid? ConfirmationToken { get; set; }
    public DateTime? ConfirmationTokenExpiresAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
