namespace Restaurant.Api.Contracts.Auth;

public sealed record CustomerLoginRequest(string Email, string Password);
