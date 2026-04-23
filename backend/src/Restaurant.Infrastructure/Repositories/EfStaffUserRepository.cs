using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories;

public sealed class EfStaffUserRepository : IStaffUserRepository
{
    private readonly AppDbContext _dbContext;

    public EfStaffUserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<StaffUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var normalized = username.Trim();

        return await _dbContext.StaffUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Username == normalized, cancellationToken);
    }

    public async Task<StaffUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StaffUsers
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<StaffUser>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.StaffUsers
            .AsNoTracking()
            .OrderBy(x => x.Username)
            .ToArrayAsync(cancellationToken);
    }

    public async Task AddAsync(StaffUser user, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.StaffUsers
            .AnyAsync(x => x.Username == user.Username, cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException("Username already exists.");
        }

        _dbContext.StaffUsers.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateRoleAsync(Guid userId, StaffRole role, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.StaffUsers
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

        if (user is null)
        {
            return false;
        }

        user.Role = role;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> SetActiveStateAsync(Guid userId, bool isActive, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.StaffUsers
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

        if (user is null)
        {
            return false;
        }

        user.IsActive = isActive;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
