using System.Collections.Concurrent;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;

namespace Restaurant.Infrastructure.Repositories;

public sealed class InMemoryRefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ConcurrentDictionary<string, RefreshTokenRecord> _tokens = new(StringComparer.Ordinal);

    public Task StoreAsync(RefreshTokenRecord record, CancellationToken cancellationToken = default)
    {
        _tokens[record.Token] = record;
        return Task.CompletedTask;
    }

    public Task<RefreshTokenRecord?> GetAsync(string token, CancellationToken cancellationToken = default)
    {
        _tokens.TryGetValue(token, out var record);
        if (record is null || record.ExpiresAtUtc <= DateTime.UtcNow)
        {
            _tokens.TryRemove(token, out _);
            return Task.FromResult<RefreshTokenRecord?>(null);
        }

        return Task.FromResult<RefreshTokenRecord?>(record);
    }

    public Task InvalidateAsync(string token, CancellationToken cancellationToken = default)
    {
        _tokens.TryRemove(token, out _);
        return Task.CompletedTask;
    }
}
