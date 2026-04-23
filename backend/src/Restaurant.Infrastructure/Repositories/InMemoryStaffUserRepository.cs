using System.Collections.Concurrent;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;

namespace Restaurant.Infrastructure.Repositories;

public sealed class InMemoryStaffUserRepository : IStaffUserRepository
{
    private readonly ConcurrentDictionary<Guid, StaffUser> _users = new();

    public InMemoryStaffUserRepository()
    {
        var admin = new StaffUser
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = StaffRole.Admin,
            IsActive = true
        };

        _users.TryAdd(admin.Id, admin);
    }

    public Task<StaffUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var normalized = username.Trim().ToUpperInvariant();
        var user = _users.Values.FirstOrDefault(x => x.Username.ToUpperInvariant() == normalized);
        return Task.FromResult(user);
    }

    public Task<StaffUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _users.TryGetValue(id, out var user);
        return Task.FromResult(user);
    }

    public Task<IReadOnlyCollection<StaffUser>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<StaffUser> users = _users.Values.OrderBy(x => x.Username).ToArray();
        return Task.FromResult(users);
    }

    public Task AddAsync(StaffUser user, CancellationToken cancellationToken = default)
    {
        if (_users.Values.Any(x => x.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Username already exists.");
        }

        _users.TryAdd(user.Id, user);
        return Task.CompletedTask;
    }

    public Task<bool> UpdateRoleAsync(Guid userId, StaffRole role, CancellationToken cancellationToken = default)
    {
        if (!_users.TryGetValue(userId, out var user))
        {
            return Task.FromResult(false);
        }

        user.Role = role;
        return Task.FromResult(true);
    }

    public Task<bool> SetActiveStateAsync(Guid userId, bool isActive, CancellationToken cancellationToken = default)
    {
        if (!_users.TryGetValue(userId, out var user))
        {
            return Task.FromResult(false);
        }

        user.IsActive = isActive;
        return Task.FromResult(true);
    }
}
