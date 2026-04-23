namespace Restaurant.Domain.Enums;

public enum ReservationStatus
{
    PendingConfirmation = 1,
    Confirmed = 2,
    Cancelled = 3,
    NoShow = 4,
    Completed = 5
}
