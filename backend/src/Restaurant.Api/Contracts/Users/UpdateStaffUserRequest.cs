using Restaurant.Domain.Enums;

namespace Restaurant.Api.Contracts.Users;

public sealed record UpdateStaffUserRequest(StaffRole? Role, bool? IsActive);
