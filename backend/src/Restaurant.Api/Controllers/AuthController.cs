using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Restaurant.Api.Contracts.Auth;
using Restaurant.Api.Options;
using Restaurant.Api.Security;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;
using Restaurant.Domain.Security;

namespace Restaurant.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IStaffUserRepository _staffUsers;
    private readonly ICustomerRepository _customers;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _tokenService;
    private readonly JwtOptions _jwtOptions;

    public AuthController(
        IStaffUserRepository staffUsers,
        ICustomerRepository customers,
        IRefreshTokenRepository refreshTokens,
        IPasswordHasher passwordHasher,
        IJwtTokenService tokenService,
        IOptions<JwtOptions> jwtOptions)
    {
        _staffUsers = staffUsers;
        _customers = customers;
        _refreshTokens = refreshTokens;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _jwtOptions = jwtOptions.Value;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> StaffLogin([FromBody] StaffLoginRequest request, CancellationToken cancellationToken)
    {
        var user = await _staffUsers.GetByUsernameAsync(request.Username, cancellationToken);
        if (user is null || !user.IsActive || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        var response = await IssueTokensAsync(user.Id.ToString(), user.Username, user.Role.ToString(), "staff", cancellationToken);
        return Ok(response);
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> RegisterCustomer([FromBody] CustomerRegisterRequest request, CancellationToken cancellationToken)
    {
        var existing = await _customers.GetByEmailAsync(request.Email, cancellationToken);
        if (existing is not null)
        {
            return Conflict(new { message = "Email already exists." });
        }

        var customer = new Customer
        {
            Email = request.Email.Trim(),
            PasswordHash = _passwordHasher.Hash(request.Password),
            FullName = request.FullName.Trim(),
            Phone = request.Phone?.Trim()
        };

        await _customers.AddAsync(customer, cancellationToken);

        var response = await IssueTokensAsync(customer.Id.ToString(), customer.Email, "Customer", "customer", cancellationToken);
        return Ok(response);
    }

    [HttpPost("customer/login")]
    public async Task<ActionResult<AuthResponse>> CustomerLogin([FromBody] CustomerLoginRequest request, CancellationToken cancellationToken)
    {
        var customer = await _customers.GetByEmailAsync(request.Email, cancellationToken);
        if (customer is null || !customer.IsActive || !_passwordHasher.Verify(request.Password, customer.PasswordHash))
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        var response = await IssueTokensAsync(customer.Id.ToString(), customer.Email, "Customer", "customer", cancellationToken);
        return Ok(response);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var existing = await _refreshTokens.GetAsync(request.RefreshToken, cancellationToken);
        if (existing is null)
        {
            return Unauthorized(new { message = "Invalid refresh token." });
        }

        await _refreshTokens.InvalidateAsync(request.RefreshToken, cancellationToken);

        string role;
        string subjectName;

        if (existing.SubjectType == "staff")
        {
            if (!Guid.TryParse(existing.SubjectId, out var userId))
            {
                return Unauthorized(new { message = "Invalid refresh token subject." });
            }

            var user = await _staffUsers.GetByIdAsync(userId, cancellationToken);
            if (user is null || !user.IsActive)
            {
                return Unauthorized(new { message = "User is no longer active." });
            }

            role = user.Role.ToString();
            subjectName = user.Username;
        }
        else
        {
            if (!Guid.TryParse(existing.SubjectId, out var customerId))
            {
                return Unauthorized(new { message = "Invalid refresh token subject." });
            }

            var customer = await _customers.GetByIdAsync(customerId, cancellationToken);
            if (customer is null || !customer.IsActive)
            {
                return Unauthorized(new { message = "Customer is no longer active." });
            }

            role = "Customer";
            subjectName = customer.Email;
        }

        var response = await IssueTokensAsync(existing.SubjectId, subjectName, role, existing.SubjectType, cancellationToken);
        return Ok(response);
    }

    private async Task<AuthResponse> IssueTokensAsync(
        string subjectId,
        string subjectName,
        string role,
        string subjectType,
        CancellationToken cancellationToken)
    {
        var accessToken = _tokenService.CreateAccessToken(subjectId, subjectName, role, subjectType);
        var refreshToken = _tokenService.CreateRefreshToken();
        var refreshTokenExpiresAt = _tokenService.GetRefreshTokenExpiryUtc();

        await _refreshTokens.StoreAsync(new RefreshTokenRecord
        {
            Token = refreshToken,
            SubjectId = subjectId,
            SubjectType = subjectType,
            ExpiresAtUtc = refreshTokenExpiresAt
        }, cancellationToken);

        return new AuthResponse(
            accessToken,
            refreshToken,
            DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenMinutes),
            role,
            subjectType);
    }
}
