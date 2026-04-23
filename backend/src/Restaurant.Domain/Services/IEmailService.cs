namespace Restaurant.Domain.Services;

public interface IEmailService
{
    Task SendReservationConfirmationAsync(string toEmail, Guid confirmationToken, CancellationToken cancellationToken = default);
}
