namespace Restaurant.Domain.Entities;

public sealed class RefreshTokenRecord
{
    public required string Token { get; set; }
    public required string SubjectId { get; set; }
    public required string SubjectType { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
}
