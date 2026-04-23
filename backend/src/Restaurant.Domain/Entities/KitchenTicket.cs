using Restaurant.Domain.Enums;

namespace Restaurant.Domain.Entities;

public sealed class KitchenTicket
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RestaurantId { get; set; }
    public Guid? ReservationId { get; set; }
    public required string Description { get; set; }
    public KitchenTicketStatus Status { get; set; } = KitchenTicketStatus.Pending;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }
}
