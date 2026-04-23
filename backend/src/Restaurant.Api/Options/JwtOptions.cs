namespace Restaurant.Api.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "Restaurant.Api";
    public string Audience { get; init; } = "Restaurant.Web";
    public string SigningKey { get; init; } = "DevOnlySigningKey_ReplaceBeforeDeploy_2026";
    public int AccessTokenMinutes { get; init; } = 15;
    public int RefreshTokenDays { get; init; } = 7;
}
