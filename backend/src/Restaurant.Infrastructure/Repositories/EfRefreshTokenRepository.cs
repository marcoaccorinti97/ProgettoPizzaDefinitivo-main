using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories;

public sealed class EfRefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _dbContext;

    public EfRefreshTokenRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task StoreAsync(RefreshTokenRecord record, CancellationToken cancellationToken = default)
    {
        _dbContext.RefreshTokens.RemoveRange(_dbContext.RefreshTokens.Where(x => x.Token == record.Token));
        _dbContext.RefreshTokens.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<RefreshTokenRecord?> GetAsync(string token, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.RefreshTokens
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Token == token, cancellationToken);

        if (record is null || record.ExpiresAtUtc <= DateTime.UtcNow)
        {
            if (record is not null)
            {
                await InvalidateAsync(token, cancellationToken);
            }

            return null;
        }

        return record;
    }

    public async Task InvalidateAsync(string token, CancellationToken cancellationToken = default)
    {
        var deleted = await _dbContext.RefreshTokens
            .Where(x => x.Token == token)
            .ExecuteDeleteAsync(cancellationToken);

        _ = deleted;
    }
}
