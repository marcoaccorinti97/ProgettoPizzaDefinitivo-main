using Restaurant.Domain.Entities;

namespace Restaurant.Domain.Repositories;

public interface IRefreshTokenRepository
{
    Task StoreAsync(RefreshTokenRecord record, CancellationToken cancellationToken = default);
    Task<RefreshTokenRecord?> GetAsync(string token, CancellationToken cancellationToken = default);
    Task InvalidateAsync(string token, CancellationToken cancellationToken = default);
}
