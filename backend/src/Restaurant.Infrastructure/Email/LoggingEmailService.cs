using Microsoft.Extensions.Logging;
using Restaurant.Domain.Services;

namespace Restaurant.Infrastructure.Email;

public sealed class LoggingEmailService : IEmailService
{
    private readonly ILogger<LoggingEmailService> _logger;

    public LoggingEmailService(ILogger<LoggingEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendReservationConfirmationAsync(string toEmail, Guid confirmationToken, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Reservation confirmation email queued. To={Email}, Token={Token}",
            toEmail,
            confirmationToken);

        return Task.CompletedTask;
    }
}
