namespace Restaurant.Api.Contracts.Users;

public sealed record StaffUserResponse(
    Guid Id,
    string Username,
    string Role,
    bool IsActive,
    DateTime CreatedAtUtc);
