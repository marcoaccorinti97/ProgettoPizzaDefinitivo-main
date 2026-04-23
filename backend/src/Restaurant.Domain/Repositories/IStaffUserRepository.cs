using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;

namespace Restaurant.Domain.Repositories;

public interface IStaffUserRepository
{
    Task<StaffUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<StaffUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<StaffUser>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(StaffUser user, CancellationToken cancellationToken = default);
    Task<bool> UpdateRoleAsync(Guid userId, StaffRole role, CancellationToken cancellationToken = default);
    Task<bool> SetActiveStateAsync(Guid userId, bool isActive, CancellationToken cancellationToken = default);
}
