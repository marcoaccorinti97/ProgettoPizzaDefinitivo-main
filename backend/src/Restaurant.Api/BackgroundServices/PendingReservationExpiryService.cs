using Microsoft.Extensions.Options;
using Restaurant.Api.Options;
using Restaurant.Domain.Repositories;

namespace Restaurant.Api.BackgroundServices;

public sealed class PendingReservationExpiryService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PendingReservationExpiryService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(5);

    public PendingReservationExpiryService(
        IServiceScopeFactory scopeFactory,
        ILogger<PendingReservationExpiryService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IReservationRepository>();
                var affected = await repository.CancelExpiredPendingAsync(DateTime.UtcNow, stoppingToken);
                if (affected > 0)
                {
                    _logger.LogInformation("Expired pending reservations cancelled: {Count}", affected);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed while cancelling expired pending reservations.");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }
}
