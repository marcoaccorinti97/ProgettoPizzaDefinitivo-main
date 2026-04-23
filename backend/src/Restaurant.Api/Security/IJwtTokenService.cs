using Restaurant.Domain.Entities;

namespace Restaurant.Api.Security;

public interface IJwtTokenService
{
    string CreateAccessToken(string subjectId, string subjectName, string role, string subjectType);
    string CreateRefreshToken();
    DateTime GetRefreshTokenExpiryUtc();
}
