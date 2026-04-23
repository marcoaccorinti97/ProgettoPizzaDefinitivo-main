using Restaurant.Domain.Enums;

namespace Restaurant.Api.Contracts.Users;

public sealed record CreateStaffUserRequest(string Username, string Password, StaffRole Role);
