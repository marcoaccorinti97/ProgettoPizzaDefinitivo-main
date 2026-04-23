# Session Handoff - 2026-04-20

## Project Goal
We are building a desktop-first restaurant management system with ASP.NET 10 Web API + EF Core (SQL Server) and Angular 21 frontend. The MVP priority is operational correctness: secure multi-role authentication, reservation creation with mandatory email confirmation window, conflict prevention, and a scalable foundation for kitchen queue and inventory workflows. The purpose is to prevent overbooking, reduce staff friction, and establish a maintainable architecture for later reporting and forecasting phases.

## Full File Tree (current project, excluding generated artifacts like node_modules/bin/obj/dist)
~~~text
backend\RestaurantManagement.slnx
backend\src\Restaurant.Api\appsettings.Development.json
backend\src\Restaurant.Api\appsettings.json
backend\src\Restaurant.Api\BackgroundServices\PendingReservationExpiryService.cs
backend\src\Restaurant.Api\Contracts\Auth\AuthResponse.cs
backend\src\Restaurant.Api\Contracts\Auth\CustomerLoginRequest.cs
backend\src\Restaurant.Api\Contracts\Auth\CustomerRegisterRequest.cs
backend\src\Restaurant.Api\Contracts\Auth\RefreshTokenRequest.cs
backend\src\Restaurant.Api\Contracts\Auth\StaffLoginRequest.cs
backend\src\Restaurant.Api\Contracts\Reservations\CreateReservationRequest.cs
backend\src\Restaurant.Api\Contracts\Reservations\ReservationConfirmationResponse.cs
backend\src\Restaurant.Api\Contracts\Reservations\ReservationResponse.cs
backend\src\Restaurant.Api\Contracts\Users\CreateStaffUserRequest.cs
backend\src\Restaurant.Api\Contracts\Users\StaffUserResponse.cs
backend\src\Restaurant.Api\Contracts\Users\UpdateStaffUserRequest.cs
backend\src\Restaurant.Api\Controllers\AuthController.cs
backend\src\Restaurant.Api\Controllers\ReservationsController.cs
backend\src\Restaurant.Api\Controllers\UsersController.cs
backend\src\Restaurant.Api\Options\JwtOptions.cs
backend\src\Restaurant.Api\Options\ReservationOptions.cs
backend\src\Restaurant.Api\Program.cs
backend\src\Restaurant.Api\Properties\launchSettings.json
backend\src\Restaurant.Api\Restaurant.Api.csproj
backend\src\Restaurant.Api\Restaurant.Api.http
backend\src\Restaurant.Api\Security\IJwtTokenService.cs
backend\src\Restaurant.Api\Security\JwtTokenService.cs
backend\src\Restaurant.Domain\Entities\Customer.cs
backend\src\Restaurant.Domain\Entities\RefreshTokenRecord.cs
backend\src\Restaurant.Domain\Entities\Reservation.cs
backend\src\Restaurant.Domain\Entities\StaffUser.cs
backend\src\Restaurant.Domain\Enums\ReservationStatus.cs
backend\src\Restaurant.Domain\Enums\StaffRole.cs
backend\src\Restaurant.Domain\Repositories\ICustomerRepository.cs
backend\src\Restaurant.Domain\Repositories\IRefreshTokenRepository.cs
backend\src\Restaurant.Domain\Repositories\IReservationRepository.cs
backend\src\Restaurant.Domain\Repositories\IStaffUserRepository.cs
backend\src\Restaurant.Domain\Restaurant.Domain.csproj
backend\src\Restaurant.Domain\Security\IPasswordHasher.cs
backend\src\Restaurant.Domain\Services\IEmailService.cs
backend\src\Restaurant.Infrastructure\Data\AppDbContext.cs
backend\src\Restaurant.Infrastructure\Data\Migrations\20260420104000_InitialAuthSchema.cs
backend\src\Restaurant.Infrastructure\Data\Migrations\20260420104000_InitialAuthSchema.Designer.cs
backend\src\Restaurant.Infrastructure\Data\Migrations\20260420105607_AddReservationsModule.cs
backend\src\Restaurant.Infrastructure\Data\Migrations\20260420105607_AddReservationsModule.Designer.cs
backend\src\Restaurant.Infrastructure\Data\Migrations\AppDbContextModelSnapshot.cs
backend\src\Restaurant.Infrastructure\Email\LoggingEmailService.cs
backend\src\Restaurant.Infrastructure\Repositories\EfCustomerRepository.cs
backend\src\Restaurant.Infrastructure\Repositories\EfRefreshTokenRepository.cs
backend\src\Restaurant.Infrastructure\Repositories\EfReservationRepository.cs
backend\src\Restaurant.Infrastructure\Repositories\EfStaffUserRepository.cs
backend\src\Restaurant.Infrastructure\Repositories\InMemoryCustomerRepository.cs
backend\src\Restaurant.Infrastructure\Repositories\InMemoryRefreshTokenRepository.cs
backend\src\Restaurant.Infrastructure\Repositories\InMemoryStaffUserRepository.cs
backend\src\Restaurant.Infrastructure\Restaurant.Infrastructure.csproj
backend\src\Restaurant.Infrastructure\Security\BcryptPasswordHasher.cs
backend\src\Restaurant.Workers\appsettings.Development.json
backend\src\Restaurant.Workers\appsettings.json
backend\src\Restaurant.Workers\Program.cs
backend\src\Restaurant.Workers\Properties\launchSettings.json
backend\src\Restaurant.Workers\Restaurant.Workers.csproj
backend\src\Restaurant.Workers\Worker.cs
backend\tests\Restaurant.Api.Tests\Restaurant.Api.Tests.csproj
backend\tests\Restaurant.Api.Tests\UnitTest1.cs
docs\agents\prompts\agent-registry.md
docs\agents\prompts\code-review-agent.md
docs\agents\prompts\team1-backend-prompts.md
docs\agents\prompts\team2-frontend-prompts.md
docs\agents\prompts\team3-quality-prompts.md
docs\agents\README.md
docs\agents\sops\review-sop.md
docs\agents\sops\team-sop.md
frontend\.editorconfig
frontend\.gitignore
frontend\.prettierrc
frontend\.vscode\extensions.json
frontend\.vscode\launch.json
frontend\.vscode\mcp.json
frontend\.vscode\tasks.json
frontend\angular.json
frontend\package.json
frontend\package-lock.json
frontend\public\favicon.ico
frontend\README.md
frontend\src\app\app.config.ts
frontend\src\app\app.html
frontend\src\app\app.routes.ts
frontend\src\app\app.scss
frontend\src\app\app.spec.ts
frontend\src\app\app.ts
frontend\src\app\core\guards\auth.guard.ts
frontend\src\app\core\guards\role.guard.ts
frontend\src\app\core\interceptors\auth.interceptor.ts
frontend\src\app\core\models\auth.models.ts
frontend\src\app\core\services\auth.service.ts
frontend\src\app\features\auth\login.page.ts
frontend\src\app\features\dashboard\dashboard.page.ts
frontend\src\app\features\unauthorized\unauthorized.page.ts
frontend\src\index.html
frontend\src\main.ts
frontend\src\styles.scss
frontend\tsconfig.app.json
frontend\tsconfig.json
frontend\tsconfig.spec.json
SESSION_HANDOFF_2026-04-20.md
~~~

## Environment & Setup
- OS: Windows
- .NET SDK: 10.0.300-preview.0.26177.108
- Node.js: v24.13.1
- npm: 11.8.0
- npx: 11.8.0
- EF CLI warning observed: tools 10.0.3 vs runtime 10.0.5

### Core dependencies (explicit)
- backend/src/Restaurant.Api/Restaurant.Api.csproj
  - Microsoft.AspNetCore.Authentication.JwtBearer 10.0.5
  - Microsoft.EntityFrameworkCore.Design 10.0.5
  - Microsoft.AspNetCore.OpenApi 10.0.5
- backend/src/Restaurant.Infrastructure/Restaurant.Infrastructure.csproj
  - BCrypt.Net-Next 4.0.3
  - Microsoft.EntityFrameworkCore.Design 10.0.5
  - Microsoft.EntityFrameworkCore.SqlServer 10.0.5
- frontend/package.json
  - Angular 21 ecosystem generated by @angular/cli@21

### Configuration / environment variables
- Current DB connection is file-configured in:
  - backend/src/Restaurant.Api/appsettings.json
  - backend/src/Restaurant.Api/appsettings.Development.json
- Connection string name: ConnectionStrings:DefaultConnection
- Current catalog: RestaurantManagementDb
- JWT and Reservation settings are in same appsettings files.

### Local run/setup steps

## Current Problem or Task
No blocking runtime/compiler error at stop. Active continuation task is to replace the logging email stub with a real SMTP adapter + retry queue, then add reservation integration tests and evolve seat-cap conflict checks to table-allocation concurrency strategy.

## Approach We Were Taking
- Layered architecture: Domain contracts -> Infrastructure adapters/repositories -> API endpoints/background services.
- Migration-first SQL schema evolution with EF Core (MigrateAsync, generated migrations, dotnet ef database update).
- Config-driven reservation behavior (capacity/duration/confirmation window).
- Keep confirmation endpoint public/idempotent and all protected actions role-scoped.
- Deliver vertical slices in priority order from plan: auth first, reservations second.

## What NOT to change
- Do not move back to master catalog; keep RestaurantManagementDb unless explicitly requested.
- Do not remove migration pipeline or migration history files.
- Do not alter established auth role boundaries and JWT+refresh flow contracts.
- Do not break existing reservation API contracts already implemented in ReservationsController.

## Next Immediate Step
Implement an SMTP-backed IEmailService with options-based configuration and retry queue semantics, then replace LoggingEmailService registration in Program.cs while keeping current reservation endpoint behavior unchanged.

## Continuation Update - 2026-04-22
- Email transport complexity was intentionally reduced for school scope.
- SMTP implementation and SMTP configuration references were removed.
- `IEmailService` is now wired to `LoggingEmailService` (placeholder/no-op transport) in API DI.
- Reservation create/confirm API behavior is unchanged; only delivery mechanism changed behind the existing abstraction.
- Reintroducing real email later should be done by adding a new transport adapter behind `IEmailService` without controller contract changes.

## Full Code Snapshot (every file created or touched)

### File: backend/RestaurantManagement.slnx
~~~slnx
<Solution>
  <Folder Name="/src/">
    <Project Path="src/Restaurant.Api/Restaurant.Api.csproj" />
    <Project Path="src/Restaurant.Domain/Restaurant.Domain.csproj" />
    <Project Path="src/Restaurant.Infrastructure/Restaurant.Infrastructure.csproj" />
    <Project Path="src/Restaurant.Workers/Restaurant.Workers.csproj" />
  </Folder>
  <Folder Name="/tests/">
    <Project Path="tests/Restaurant.Api.Tests/Restaurant.Api.Tests.csproj" />
  </Folder>
</Solution>
~~~

### File: backend/src/Restaurant.Api/Restaurant.Api.csproj
~~~csproj
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="10.0.5" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.5">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.5" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\Restaurant.Domain\Restaurant.Domain.csproj" />
    <ProjectReference Include="..\Restaurant.Infrastructure\Restaurant.Infrastructure.csproj" />
  </ItemGroup>

</Project>
~~~

### File: backend/src/Restaurant.Api/Program.cs
~~~cs
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Restaurant.Api.BackgroundServices;
using Restaurant.Api.Options;
using Restaurant.Api.Security;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;
using Restaurant.Domain.Security;
using Restaurant.Domain.Services;
using Restaurant.Infrastructure.Data;
using Restaurant.Infrastructure.Email;
using Restaurant.Infrastructure.Repositories;
using Restaurant.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.Configure<ReservationOptions>(builder.Configuration.GetSection(ReservationOptions.SectionName));

var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(defaultConnection));

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<IStaffUserRepository, EfStaffUserRepository>();
builder.Services.AddScoped<ICustomerRepository, EfCustomerRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, EfRefreshTokenRepository>();
builder.Services.AddScoped<IReservationRepository, EfReservationRepository>();
builder.Services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
builder.Services.AddScoped<IEmailService, LoggingEmailService>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
builder.Services.AddHostedService<PendingReservationExpiryService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var dbContext = services.GetRequiredService<AppDbContext>();
    var passwordHasher = services.GetRequiredService<IPasswordHasher>();

    await dbContext.Database.MigrateAsync();

    if (!await dbContext.StaffUsers.AnyAsync())
    {
        dbContext.StaffUsers.Add(new StaffUser
        {
            Username = "admin",
            PasswordHash = passwordHasher.Hash("Admin123!"),
            Role = StaffRole.Admin,
            IsActive = true
        });

        await dbContext.SaveChangesAsync();
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
~~~

### File: backend/src/Restaurant.Api/appsettings.json
~~~json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=localhost\\SQLEXPRESS02;Initial Catalog=RestaurantManagementDb;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0"
  },
  "Jwt": {
    "Issuer": "Restaurant.Api",
    "Audience": "Restaurant.Web",
    "SigningKey": "ChangeThisSuperSecretSigningKeyForProd_2026",
    "AccessTokenMinutes": 15,
    "RefreshTokenDays": 7
  },
  "Reservations": {
    "MaxSeatsPerSlot": 40,
    "DefaultDurationMinutes": 120,
    "ConfirmationWindowMinutes": 30
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
~~~

### File: backend/src/Restaurant.Api/appsettings.Development.json
~~~json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=localhost\\SQLEXPRESS02;Initial Catalog=RestaurantManagementDb;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0"
  },
  "Jwt": {
    "Issuer": "Restaurant.Api",
    "Audience": "Restaurant.Web",
    "SigningKey": "DevOnlySigningKey_ReplaceBeforeDeploy_2026",
    "AccessTokenMinutes": 15,
    "RefreshTokenDays": 7
  },
  "Reservations": {
    "MaxSeatsPerSlot": 40,
    "DefaultDurationMinutes": 120,
    "ConfirmationWindowMinutes": 30
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
~~~

### File: backend/src/Restaurant.Api/Options/JwtOptions.cs
~~~cs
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
~~~

### File: backend/src/Restaurant.Api/Options/ReservationOptions.cs
~~~cs
namespace Restaurant.Api.Options;

public sealed class ReservationOptions
{
    public const string SectionName = "Reservations";

    public int MaxSeatsPerSlot { get; init; } = 40;
    public int DefaultDurationMinutes { get; init; } = 120;
    public int ConfirmationWindowMinutes { get; init; } = 30;
}
~~~

### File: backend/src/Restaurant.Api/Security/IJwtTokenService.cs
~~~cs
using Restaurant.Domain.Entities;

namespace Restaurant.Api.Security;

public interface IJwtTokenService
{
    string CreateAccessToken(string subjectId, string subjectName, string role, string subjectType);
    string CreateRefreshToken();
    DateTime GetRefreshTokenExpiryUtc();
}
~~~

### File: backend/src/Restaurant.Api/Security/JwtTokenService.cs
~~~cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Restaurant.Api.Options;

namespace Restaurant.Api.Security;

public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtOptions _options;
    private readonly SigningCredentials _signingCredentials;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        _signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    }

    public string CreateAccessToken(string subjectId, string subjectName, string role, string subjectType)
    {
        var now = DateTime.UtcNow;
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, subjectId),
            new Claim(JwtRegisteredClaimNames.UniqueName, subjectName),
            new Claim(ClaimTypes.Role, role),
            new Claim("subject_type", subjectType)
        };

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(_options.AccessTokenMinutes),
            signingCredentials: _signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string CreateRefreshToken()
    {
        Span<byte> bytes = stackalloc byte[64];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToBase64String(bytes);
    }

    public DateTime GetRefreshTokenExpiryUtc() => DateTime.UtcNow.AddDays(_options.RefreshTokenDays);
}
~~~

### File: backend/src/Restaurant.Api/Contracts/Auth/StaffLoginRequest.cs
~~~cs
namespace Restaurant.Api.Contracts.Auth;

public sealed record StaffLoginRequest(string Username, string Password);
~~~

### File: backend/src/Restaurant.Api/Contracts/Auth/CustomerRegisterRequest.cs
~~~cs
namespace Restaurant.Api.Contracts.Auth;

public sealed record CustomerRegisterRequest(string Email, string Password, string FullName, string? Phone);
~~~

### File: backend/src/Restaurant.Api/Contracts/Auth/CustomerLoginRequest.cs
~~~cs
namespace Restaurant.Api.Contracts.Auth;

public sealed record CustomerLoginRequest(string Email, string Password);
~~~

### File: backend/src/Restaurant.Api/Contracts/Auth/RefreshTokenRequest.cs
~~~cs
namespace Restaurant.Api.Contracts.Auth;

public sealed record RefreshTokenRequest(string RefreshToken);
~~~

### File: backend/src/Restaurant.Api/Contracts/Auth/AuthResponse.cs
~~~cs
namespace Restaurant.Api.Contracts.Auth;

public sealed record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    string Role,
    string SubjectType);
~~~

### File: backend/src/Restaurant.Api/Contracts/Users/CreateStaffUserRequest.cs
~~~cs
using Restaurant.Domain.Enums;

namespace Restaurant.Api.Contracts.Users;

public sealed record CreateStaffUserRequest(string Username, string Password, StaffRole Role);
~~~

### File: backend/src/Restaurant.Api/Contracts/Users/UpdateStaffUserRequest.cs
~~~cs
using Restaurant.Domain.Enums;

namespace Restaurant.Api.Contracts.Users;

public sealed record UpdateStaffUserRequest(StaffRole? Role, bool? IsActive);
~~~

### File: backend/src/Restaurant.Api/Contracts/Users/StaffUserResponse.cs
~~~cs
namespace Restaurant.Api.Contracts.Users;

public sealed record StaffUserResponse(
    Guid Id,
    string Username,
    string Role,
    bool IsActive,
    DateTime CreatedAtUtc);
~~~

### File: backend/src/Restaurant.Api/Contracts/Reservations/CreateReservationRequest.cs
~~~cs
namespace Restaurant.Api.Contracts.Reservations;

public sealed record CreateReservationRequest(
    int PartySize,
    DateTime StartTimeUtc,
    int? DurationMinutes,
    string? CustomerEmail);
~~~

### File: backend/src/Restaurant.Api/Contracts/Reservations/ReservationResponse.cs
~~~cs
namespace Restaurant.Api.Contracts.Reservations;

public sealed record ReservationResponse(
    Guid ReservationId,
    string Status,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc,
    string CustomerEmail,
    int PartySize);
~~~

### File: backend/src/Restaurant.Api/Contracts/Reservations/ReservationConfirmationResponse.cs
~~~cs
namespace Restaurant.Api.Contracts.Reservations;

public sealed record ReservationConfirmationResponse(Guid ReservationId, string Status);
~~~

### File: backend/src/Restaurant.Api/Controllers/AuthController.cs
~~~cs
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
~~~

### File: backend/src/Restaurant.Api/Controllers/UsersController.cs
~~~cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Api.Contracts.Users;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;
using Restaurant.Domain.Security;

namespace Restaurant.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Policy = "AdminOnly")]
public sealed class UsersController : ControllerBase
{
    private readonly IStaffUserRepository _staffUsers;
    private readonly IPasswordHasher _passwordHasher;

    public UsersController(IStaffUserRepository staffUsers, IPasswordHasher passwordHasher)
    {
        _staffUsers = staffUsers;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<StaffUserResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var users = await _staffUsers.GetAllAsync(cancellationToken);
        var response = users
            .Select(x => new StaffUserResponse(x.Id, x.Username, x.Role.ToString(), x.IsActive, x.CreatedAtUtc))
            .ToArray();

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<StaffUserResponse>> Create([FromBody] CreateStaffUserRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = new StaffUser
            {
                Username = request.Username.Trim(),
                PasswordHash = _passwordHasher.Hash(request.Password),
                Role = request.Role,
                IsActive = true
            };

            await _staffUsers.AddAsync(user, cancellationToken);

            return CreatedAtAction(nameof(GetAll), new { id = user.Id },
                new StaffUserResponse(user.Id, user.Username, user.Role.ToString(), user.IsActive, user.CreatedAtUtc));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStaffUserRequest request, CancellationToken cancellationToken)
    {
        var found = await _staffUsers.GetByIdAsync(id, cancellationToken);
        if (found is null)
        {
            return NotFound();
        }

        if (request.Role.HasValue)
        {
            await _staffUsers.UpdateRoleAsync(id, request.Role.Value, cancellationToken);
        }

        if (request.IsActive.HasValue)
        {
            await _staffUsers.SetActiveStateAsync(id, request.IsActive.Value, cancellationToken);
        }

        return NoContent();
    }
}
~~~

### File: backend/src/Restaurant.Api/Controllers/ReservationsController.cs
~~~cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Restaurant.Api.Contracts.Reservations;
using Restaurant.Api.Options;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;
using Restaurant.Domain.Services;

namespace Restaurant.Api.Controllers;

[ApiController]
public sealed class ReservationsController : ControllerBase
{
    private readonly IReservationRepository _reservations;
    private readonly IEmailService _emailService;
    private readonly ReservationOptions _options;

    public ReservationsController(
        IReservationRepository reservations,
        IEmailService emailService,
        IOptions<ReservationOptions> options)
    {
        _reservations = reservations;
        _emailService = emailService;
        _options = options.Value;
    }

    [HttpPost("api/restaurants/{restaurantId:guid}/reservations")]
    [Authorize]
    public async Task<ActionResult<ReservationResponse>> CreateReservation(
        Guid restaurantId,
        [FromBody] CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        if (request.PartySize <= 0)
        {
            return BadRequest(new { message = "PartySize must be greater than zero." });
        }

        var durationMinutes = request.DurationMinutes.GetValueOrDefault(_options.DefaultDurationMinutes);
        if (durationMinutes <= 0)
        {
            return BadRequest(new { message = "DurationMinutes must be greater than zero." });
        }

        var start = DateTime.SpecifyKind(request.StartTimeUtc, DateTimeKind.Utc);
        var end = start.AddMinutes(durationMinutes);

        var customerEmail = ResolveReservationEmail(request.CustomerEmail);
        if (string.IsNullOrWhiteSpace(customerEmail))
        {
            return BadRequest(new { message = "CustomerEmail is required." });
        }

        var usedSeats = await _reservations.GetOverlappingActiveSeatUsageAsync(restaurantId, start, end, cancellationToken);
        if (usedSeats + request.PartySize > _options.MaxSeatsPerSlot)
        {
            return Conflict(new { message = "No capacity available for the selected time window." });
        }

        var token = Guid.NewGuid();
        var reservation = new Reservation
        {
            RestaurantId = restaurantId,
            CustomerId = ResolveCustomerId(),
            CustomerEmail = customerEmail,
            PartySize = request.PartySize,
            StartTimeUtc = start,
            EndTimeUtc = end,
            Status = ReservationStatus.PendingConfirmation,
            ConfirmationToken = token,
            ConfirmationTokenExpiresAtUtc = DateTime.UtcNow.AddMinutes(_options.ConfirmationWindowMinutes)
        };

        await _reservations.AddAsync(reservation, cancellationToken);
        await _emailService.SendReservationConfirmationAsync(customerEmail, token, cancellationToken);

        return CreatedAtAction(
            nameof(GetByCustomer),
            new { },
            new ReservationResponse(
                reservation.Id,
                reservation.Status.ToString(),
                reservation.StartTimeUtc,
                reservation.EndTimeUtc,
                reservation.CustomerEmail,
                reservation.PartySize));
    }

    [HttpGet("api/reservations/confirm")]
    [AllowAnonymous]
    public async Task<ActionResult<ReservationConfirmationResponse>> Confirm([FromQuery] Guid token, CancellationToken cancellationToken)
    {
        var reservation = await _reservations.GetByConfirmationTokenAsync(token, cancellationToken);
        if (reservation is null)
        {
            return NotFound(new { message = "Reservation confirmation token not found." });
        }

        if (reservation.Status == ReservationStatus.Confirmed)
        {
            return Ok(new ReservationConfirmationResponse(reservation.Id, reservation.Status.ToString()));
        }

        if (reservation.ConfirmationTokenExpiresAtUtc is not null && reservation.ConfirmationTokenExpiresAtUtc <= DateTime.UtcNow)
        {
            return StatusCode(StatusCodes.Status410Gone, new { message = "Confirmation link expired." });
        }

        await _reservations.ConfirmAsync(reservation.Id, cancellationToken);
        return Ok(new ReservationConfirmationResponse(reservation.Id, ReservationStatus.Confirmed.ToString()));
    }

    [HttpGet("api/customers/me/reservations")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<IReadOnlyCollection<ReservationResponse>>> GetByCustomer(CancellationToken cancellationToken)
    {
        var customerId = ResolveCustomerId();
        if (customerId is null)
        {
            return Forbid();
        }

        var reservations = await _reservations.GetByCustomerIdAsync(customerId.Value, cancellationToken);
        var response = reservations
            .Select(x => new ReservationResponse(x.Id, x.Status.ToString(), x.StartTimeUtc, x.EndTimeUtc, x.CustomerEmail, x.PartySize))
            .ToArray();

        return Ok(response);
    }

    [HttpDelete("api/reservations/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var reservation = await _reservations.GetByIdAsync(id, cancellationToken);
        if (reservation is null)
        {
            return NotFound();
        }

        if (User.IsInRole("Customer"))
        {
            var customerId = ResolveCustomerId();
            if (customerId is null || reservation.CustomerId != customerId)
            {
                return Forbid();
            }
        }

        await _reservations.CancelAsync(id, cancellationToken);
        return NoContent();
    }

    private string? ResolveReservationEmail(string? requestEmail)
    {
        var subjectType = User.FindFirstValue("subject_type");
        if (string.Equals(subjectType, "customer", StringComparison.OrdinalIgnoreCase))
        {
            return User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? requestEmail?.Trim();
        }

        return requestEmail?.Trim();
    }

    private Guid? ResolveCustomerId()
    {
        var subjectType = User.FindFirstValue("subject_type");
        if (!string.Equals(subjectType, "customer", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var subject = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (Guid.TryParse(subject, out var customerId))
        {
            return customerId;
        }

        return null;
    }
}
~~~

### File: backend/src/Restaurant.Api/BackgroundServices/PendingReservationExpiryService.cs
~~~cs
using Microsoft.Extensions.Options;
using Restaurant.Api.Options;
using Restaurant.Domain.Repositories;

namespace Restaurant.Api.BackgroundServices;

public sealed class PendingReservationExpiryService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PendingReservationExpiryService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(5);

    public PendingReservationExpiryService(
        IServiceScopeFactory scopeFactory,
        ILogger<PendingReservationExpiryService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IReservationRepository>();
                var affected = await repository.CancelExpiredPendingAsync(DateTime.UtcNow, stoppingToken);
                if (affected > 0)
                {
                    _logger.LogInformation("Expired pending reservations cancelled: {Count}", affected);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed while cancelling expired pending reservations.");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }
}
~~~

### File: backend/src/Restaurant.Domain/Restaurant.Domain.csproj
~~~csproj
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
~~~

### File: backend/src/Restaurant.Domain/Enums/StaffRole.cs
~~~cs
namespace Restaurant.Domain.Enums;

public enum StaffRole
{
    Admin = 1,
    SuperAdmin = 2,
    Kitchen = 3,
    Waiter = 4,
    Host = 5
}
~~~

### File: backend/src/Restaurant.Domain/Enums/ReservationStatus.cs
~~~cs
namespace Restaurant.Domain.Enums;

public enum ReservationStatus
{
    PendingConfirmation = 1,
    Confirmed = 2,
    Cancelled = 3,
    NoShow = 4,
    Completed = 5
}
~~~

### File: backend/src/Restaurant.Domain/Entities/StaffUser.cs
~~~cs
using Restaurant.Domain.Enums;

namespace Restaurant.Domain.Entities;

public sealed class StaffUser
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public StaffRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
~~~

### File: backend/src/Restaurant.Domain/Entities/Customer.cs
~~~cs
namespace Restaurant.Domain.Entities;

public sealed class Customer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string FullName { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
~~~

### File: backend/src/Restaurant.Domain/Entities/RefreshTokenRecord.cs
~~~cs
namespace Restaurant.Domain.Entities;

public sealed class RefreshTokenRecord
{
    public required string Token { get; set; }
    public required string SubjectId { get; set; }
    public required string SubjectType { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
}
~~~

### File: backend/src/Restaurant.Domain/Entities/Reservation.cs
~~~cs
using Restaurant.Domain.Enums;

namespace Restaurant.Domain.Entities;

public sealed class Reservation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RestaurantId { get; set; }
    public Guid? CustomerId { get; set; }
    public required string CustomerEmail { get; set; }
    public int PartySize { get; set; }
    public DateTime StartTimeUtc { get; set; }
    public DateTime EndTimeUtc { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.PendingConfirmation;
    public Guid? ConfirmationToken { get; set; }
    public DateTime? ConfirmationTokenExpiresAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
~~~

### File: backend/src/Restaurant.Domain/Repositories/IStaffUserRepository.cs
~~~cs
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
~~~

### File: backend/src/Restaurant.Domain/Repositories/ICustomerRepository.cs
~~~cs
using Restaurant.Domain.Entities;

namespace Restaurant.Domain.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Customer customer, CancellationToken cancellationToken = default);
}
~~~

### File: backend/src/Restaurant.Domain/Repositories/IRefreshTokenRepository.cs
~~~cs
using Restaurant.Domain.Entities;

namespace Restaurant.Domain.Repositories;

public interface IRefreshTokenRepository
{
    Task StoreAsync(RefreshTokenRecord record, CancellationToken cancellationToken = default);
    Task<RefreshTokenRecord?> GetAsync(string token, CancellationToken cancellationToken = default);
    Task InvalidateAsync(string token, CancellationToken cancellationToken = default);
}
~~~

### File: backend/src/Restaurant.Domain/Repositories/IReservationRepository.cs
~~~cs
using Restaurant.Domain.Entities;

namespace Restaurant.Domain.Repositories;

public interface IReservationRepository
{
    Task<int> GetOverlappingActiveSeatUsageAsync(Guid restaurantId, DateTime startTimeUtc, DateTime endTimeUtc, CancellationToken cancellationToken = default);
    Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default);
    Task<Reservation?> GetByConfirmationTokenAsync(Guid token, CancellationToken cancellationToken = default);
    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Reservation>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<bool> ConfirmAsync(Guid reservationId, CancellationToken cancellationToken = default);
    Task<bool> CancelAsync(Guid reservationId, CancellationToken cancellationToken = default);
    Task<int> CancelExpiredPendingAsync(DateTime utcNow, CancellationToken cancellationToken = default);
}
~~~

### File: backend/src/Restaurant.Domain/Security/IPasswordHasher.cs
~~~cs
namespace Restaurant.Domain.Security;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
~~~

### File: backend/src/Restaurant.Domain/Services/IEmailService.cs
~~~cs
namespace Restaurant.Domain.Services;

public interface IEmailService
{
    Task SendReservationConfirmationAsync(string toEmail, Guid confirmationToken, CancellationToken cancellationToken = default);
}
~~~

### File: backend/src/Restaurant.Infrastructure/Restaurant.Infrastructure.csproj
~~~csproj
<Project Sdk="Microsoft.NET.Sdk">

  <ItemGroup>
    <PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.5">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.5" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\Restaurant.Domain\Restaurant.Domain.csproj" />
  </ItemGroup>

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
~~~

### File: backend/src/Restaurant.Infrastructure/Security/BcryptPasswordHasher.cs
~~~cs
using Restaurant.Domain.Security;

namespace Restaurant.Infrastructure.Security;

public sealed class BcryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}
~~~

### File: backend/src/Restaurant.Infrastructure/Data/AppDbContext.cs
~~~cs
using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;

namespace Restaurant.Infrastructure.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<StaffUser> StaffUsers => Set<StaffUser>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<RefreshTokenRecord> RefreshTokens => Set<RefreshTokenRecord>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StaffUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Username).HasMaxLength(100).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
            entity.Property(x => x.Role).HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<RefreshTokenRecord>(entity =>
        {
            entity.ToTable("RefreshTokens");
            entity.HasKey(x => x.Token);
            entity.Property(x => x.Token).HasMaxLength(128).IsRequired();
            entity.Property(x => x.SubjectId).HasMaxLength(64).IsRequired();
            entity.Property(x => x.SubjectType).HasMaxLength(30).IsRequired();
            entity.Property(x => x.ExpiresAtUtc).IsRequired();
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("Reservations");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CustomerEmail).HasMaxLength(320).IsRequired();
            entity.Property(x => x.PartySize).IsRequired();
            entity.Property(x => x.StartTimeUtc).IsRequired();
            entity.Property(x => x.EndTimeUtc).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.HasIndex(x => x.ConfirmationToken).IsUnique();
            entity.HasIndex(x => new { x.RestaurantId, x.StartTimeUtc, x.EndTimeUtc });
            entity.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
~~~

### File: backend/src/Restaurant.Infrastructure/Repositories/InMemoryStaffUserRepository.cs
~~~cs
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
~~~

### File: backend/src/Restaurant.Infrastructure/Repositories/InMemoryCustomerRepository.cs
~~~cs
using System.Collections.Concurrent;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;

namespace Restaurant.Infrastructure.Repositories;

public sealed class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly ConcurrentDictionary<Guid, Customer> _customers = new();

    public Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToUpperInvariant();
        var customer = _customers.Values.FirstOrDefault(x => x.Email.ToUpperInvariant() == normalized);
        return Task.FromResult(customer);
    }

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _customers.TryGetValue(id, out var customer);
        return Task.FromResult(customer);
    }

    public Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        if (_customers.Values.Any(x => x.Email.Equals(customer.Email, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Email already exists.");
        }

        _customers.TryAdd(customer.Id, customer);
        return Task.CompletedTask;
    }
}
~~~

### File: backend/src/Restaurant.Infrastructure/Repositories/InMemoryRefreshTokenRepository.cs
~~~cs
using System.Collections.Concurrent;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;

namespace Restaurant.Infrastructure.Repositories;

public sealed class InMemoryRefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ConcurrentDictionary<string, RefreshTokenRecord> _tokens = new(StringComparer.Ordinal);

    public Task StoreAsync(RefreshTokenRecord record, CancellationToken cancellationToken = default)
    {
        _tokens[record.Token] = record;
        return Task.CompletedTask;
    }

    public Task<RefreshTokenRecord?> GetAsync(string token, CancellationToken cancellationToken = default)
    {
        _tokens.TryGetValue(token, out var record);
        if (record is null || record.ExpiresAtUtc <= DateTime.UtcNow)
        {
            _tokens.TryRemove(token, out _);
            return Task.FromResult<RefreshTokenRecord?>(null);
        }

        return Task.FromResult<RefreshTokenRecord?>(record);
    }

    public Task InvalidateAsync(string token, CancellationToken cancellationToken = default)
    {
        _tokens.TryRemove(token, out _);
        return Task.CompletedTask;
    }
}
~~~

### File: backend/src/Restaurant.Infrastructure/Repositories/EfStaffUserRepository.cs
~~~cs
using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories;

public sealed class EfStaffUserRepository : IStaffUserRepository
{
    private readonly AppDbContext _dbContext;

    public EfStaffUserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<StaffUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var normalized = username.Trim();

        return await _dbContext.StaffUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Username == normalized, cancellationToken);
    }

    public async Task<StaffUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StaffUsers
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<StaffUser>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.StaffUsers
            .AsNoTracking()
            .OrderBy(x => x.Username)
            .ToArrayAsync(cancellationToken);
    }

    public async Task AddAsync(StaffUser user, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.StaffUsers
            .AnyAsync(x => x.Username == user.Username, cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException("Username already exists.");
        }

        _dbContext.StaffUsers.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateRoleAsync(Guid userId, StaffRole role, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.StaffUsers
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

        if (user is null)
        {
            return false;
        }

        user.Role = role;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> SetActiveStateAsync(Guid userId, bool isActive, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.StaffUsers
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

        if (user is null)
        {
            return false;
        }

        user.IsActive = isActive;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
~~~

### File: backend/src/Restaurant.Infrastructure/Repositories/EfCustomerRepository.cs
~~~cs
using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories;

public sealed class EfCustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _dbContext;

    public EfCustomerRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim();

        return await _dbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == normalized, cancellationToken);
    }

    public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.Customers
            .AnyAsync(x => x.Email == customer.Email, cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException("Email already exists.");
        }

        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
~~~

### File: backend/src/Restaurant.Infrastructure/Repositories/EfRefreshTokenRepository.cs
~~~cs
using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories;

public sealed class EfRefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _dbContext;

    public EfRefreshTokenRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task StoreAsync(RefreshTokenRecord record, CancellationToken cancellationToken = default)
    {
        _dbContext.RefreshTokens.RemoveRange(_dbContext.RefreshTokens.Where(x => x.Token == record.Token));
        _dbContext.RefreshTokens.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<RefreshTokenRecord?> GetAsync(string token, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.RefreshTokens
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Token == token, cancellationToken);

        if (record is null || record.ExpiresAtUtc <= DateTime.UtcNow)
        {
            if (record is not null)
            {
                await InvalidateAsync(token, cancellationToken);
            }

            return null;
        }

        return record;
    }

    public async Task InvalidateAsync(string token, CancellationToken cancellationToken = default)
    {
        var deleted = await _dbContext.RefreshTokens
            .Where(x => x.Token == token)
            .ExecuteDeleteAsync(cancellationToken);

        _ = deleted;
    }
}
~~~

### File: backend/src/Restaurant.Infrastructure/Repositories/EfReservationRepository.cs
~~~cs
using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories;

public sealed class EfReservationRepository : IReservationRepository
{
    private readonly AppDbContext _dbContext;

    public EfReservationRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> GetOverlappingActiveSeatUsageAsync(Guid restaurantId, DateTime startTimeUtc, DateTime endTimeUtc, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations
            .Where(x => x.RestaurantId == restaurantId)
            .Where(x => x.Status == ReservationStatus.PendingConfirmation || x.Status == ReservationStatus.Confirmed)
            .Where(x => x.StartTimeUtc < endTimeUtc && x.EndTimeUtc > startTimeUtc)
            .SumAsync(x => x.PartySize, cancellationToken);
    }

    public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        _dbContext.Reservations.Add(reservation);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Reservation?> GetByConfirmationTokenAsync(Guid token, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations
            .FirstOrDefaultAsync(x => x.ConfirmationToken == token, cancellationToken);
    }

    public async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Reservation>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations
            .AsNoTracking()
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.StartTimeUtc)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<bool> ConfirmAsync(Guid reservationId, CancellationToken cancellationToken = default)
    {
        var reservation = await _dbContext.Reservations.FirstOrDefaultAsync(x => x.Id == reservationId, cancellationToken);
        if (reservation is null)
        {
            return false;
        }

        if (reservation.Status == ReservationStatus.Confirmed)
        {
            return true;
        }

        reservation.Status = ReservationStatus.Confirmed;
        reservation.ConfirmationToken = null;
        reservation.ConfirmationTokenExpiresAtUtc = null;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> CancelAsync(Guid reservationId, CancellationToken cancellationToken = default)
    {
        var reservation = await _dbContext.Reservations.FirstOrDefaultAsync(x => x.Id == reservationId, cancellationToken);
        if (reservation is null)
        {
            return false;
        }

        reservation.Status = ReservationStatus.Cancelled;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<int> CancelExpiredPendingAsync(DateTime utcNow, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations
            .Where(x => x.Status == ReservationStatus.PendingConfirmation)
            .Where(x => x.ConfirmationTokenExpiresAtUtc != null && x.ConfirmationTokenExpiresAtUtc <= utcNow)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(x => x.Status, ReservationStatus.Cancelled),
                cancellationToken);
    }
}
~~~

### File: backend/src/Restaurant.Infrastructure/Email/LoggingEmailService.cs
~~~cs
using Microsoft.Extensions.Logging;
using Restaurant.Domain.Services;

namespace Restaurant.Infrastructure.Email;

public sealed class LoggingEmailService : IEmailService
{
    private readonly ILogger<LoggingEmailService> _logger;

    public LoggingEmailService(ILogger<LoggingEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendReservationConfirmationAsync(string toEmail, Guid confirmationToken, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Reservation confirmation email queued. To={Email}, Token={Token}",
            toEmail,
            confirmationToken);

        return Task.CompletedTask;
    }
}
~~~

### File: backend/src/Restaurant.Infrastructure/Data/Migrations/20260420104000_InitialAuthSchema.cs
~~~cs
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialAuthSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Token = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    SubjectId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    SubjectType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Token);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
~~~

### File: backend/src/Restaurant.Infrastructure/Data/Migrations/20260420104000_InitialAuthSchema.Designer.cs
~~~cs
// <auto-generated />
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Restaurant.Infrastructure.Data;

#nullable disable

namespace Restaurant.Infrastructure.Data.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20260420104000_InitialAuthSchema")]
    partial class InitialAuthSchema
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.5")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Restaurant.Domain.Entities.Customer", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("CreatedAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(320)
                        .HasColumnType("nvarchar(320)");

                    b.Property<string>("FullName")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.Property<string>("Phone")
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("Id");

                    b.HasIndex("Email")
                        .IsUnique();

                    b.ToTable("Customers", (string)null);
                });

            modelBuilder.Entity("Restaurant.Domain.Entities.RefreshTokenRecord", b =>
                {
                    b.Property<string>("Token")
                        .HasMaxLength(128)
                        .HasColumnType("nvarchar(128)");

                    b.Property<DateTime>("ExpiresAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<string>("SubjectId")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<string>("SubjectType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("Token");

                    b.ToTable("RefreshTokens", (string)null);
                });

            modelBuilder.Entity("Restaurant.Domain.Entities.StaffUser", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("CreatedAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.Property<string>("Role")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("Username")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("Id");

                    b.HasIndex("Username")
                        .IsUnique();

                    b.ToTable("Users", (string)null);
                });
#pragma warning restore 612, 618
        }
    }
}
~~~

### File: backend/src/Restaurant.Infrastructure/Data/Migrations/20260420105607_AddReservationsModule.cs
~~~cs
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationsModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RestaurantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CustomerEmail = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    PartySize = table.Column<int>(type: "int", nullable: false),
                    StartTimeUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTimeUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ConfirmationToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ConfirmationTokenExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_ConfirmationToken",
                table: "Reservations",
                column: "ConfirmationToken",
                unique: true,
                filter: "[ConfirmationToken] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CustomerId",
                table: "Reservations",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_RestaurantId_StartTimeUtc_EndTimeUtc",
                table: "Reservations",
                columns: new[] { "RestaurantId", "StartTimeUtc", "EndTimeUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reservations");
        }
    }
}
~~~

### File: backend/src/Restaurant.Infrastructure/Data/Migrations/20260420105607_AddReservationsModule.Designer.cs
~~~cs
// <auto-generated />
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Restaurant.Infrastructure.Data;

#nullable disable

namespace Restaurant.Infrastructure.Data.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20260420105607_AddReservationsModule")]
    partial class AddReservationsModule
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.5")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Restaurant.Domain.Entities.Customer", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("CreatedAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(320)
                        .HasColumnType("nvarchar(320)");

                    b.Property<string>("FullName")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.Property<string>("Phone")
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("Id");

                    b.HasIndex("Email")
                        .IsUnique();

                    b.ToTable("Customers", (string)null);
                });

            modelBuilder.Entity("Restaurant.Domain.Entities.RefreshTokenRecord", b =>
                {
                    b.Property<string>("Token")
                        .HasMaxLength(128)
                        .HasColumnType("nvarchar(128)");

                    b.Property<DateTime>("ExpiresAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<string>("SubjectId")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<string>("SubjectType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("Token");

                    b.ToTable("RefreshTokens", (string)null);
                });

            modelBuilder.Entity("Restaurant.Domain.Entities.Reservation", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<Guid?>("ConfirmationToken")
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime?>("ConfirmationTokenExpiresAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("CreatedAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<string>("CustomerEmail")
                        .IsRequired()
                        .HasMaxLength(320)
                        .HasColumnType("nvarchar(320)");

                    b.Property<Guid?>("CustomerId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("EndTimeUtc")
                        .HasColumnType("datetime2");

                    b.Property<int>("PartySize")
                        .HasColumnType("int");

                    b.Property<Guid>("RestaurantId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("StartTimeUtc")
                        .HasColumnType("datetime2");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(40)
                        .HasColumnType("nvarchar(40)");

                    b.HasKey("Id");

                    b.HasIndex("ConfirmationToken")
                        .IsUnique()
                        .HasFilter("[ConfirmationToken] IS NOT NULL");

                    b.HasIndex("CustomerId");

                    b.HasIndex("RestaurantId", "StartTimeUtc", "EndTimeUtc");

                    b.ToTable("Reservations", (string)null);
                });

            modelBuilder.Entity("Restaurant.Domain.Entities.StaffUser", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("CreatedAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.Property<string>("Role")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("Username")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("Id");

                    b.HasIndex("Username")
                        .IsUnique();

                    b.ToTable("Users", (string)null);
                });

            modelBuilder.Entity("Restaurant.Domain.Entities.Reservation", b =>
                {
                    b.HasOne("Restaurant.Domain.Entities.Customer", null)
                        .WithMany()
                        .HasForeignKey("CustomerId")
                        .OnDelete(DeleteBehavior.SetNull);
                });
#pragma warning restore 612, 618
        }
    }
}
~~~

### File: backend/src/Restaurant.Infrastructure/Data/Migrations/AppDbContextModelSnapshot.cs
~~~cs
// <auto-generated />
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Restaurant.Infrastructure.Data;

#nullable disable

namespace Restaurant.Infrastructure.Data.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.5")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Restaurant.Domain.Entities.Customer", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("CreatedAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(320)
                        .HasColumnType("nvarchar(320)");

                    b.Property<string>("FullName")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.Property<string>("Phone")
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("Id");

                    b.HasIndex("Email")
                        .IsUnique();

                    b.ToTable("Customers", (string)null);
                });

            modelBuilder.Entity("Restaurant.Domain.Entities.RefreshTokenRecord", b =>
                {
                    b.Property<string>("Token")
                        .HasMaxLength(128)
                        .HasColumnType("nvarchar(128)");

                    b.Property<DateTime>("ExpiresAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<string>("SubjectId")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<string>("SubjectType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("Token");

                    b.ToTable("RefreshTokens", (string)null);
                });

            modelBuilder.Entity("Restaurant.Domain.Entities.Reservation", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<Guid?>("ConfirmationToken")
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime?>("ConfirmationTokenExpiresAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("CreatedAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<string>("CustomerEmail")
                        .IsRequired()
                        .HasMaxLength(320)
                        .HasColumnType("nvarchar(320)");

                    b.Property<Guid?>("CustomerId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("EndTimeUtc")
                        .HasColumnType("datetime2");

                    b.Property<int>("PartySize")
                        .HasColumnType("int");

                    b.Property<Guid>("RestaurantId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("StartTimeUtc")
                        .HasColumnType("datetime2");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(40)
                        .HasColumnType("nvarchar(40)");

                    b.HasKey("Id");

                    b.HasIndex("ConfirmationToken")
                        .IsUnique()
                        .HasFilter("[ConfirmationToken] IS NOT NULL");

                    b.HasIndex("CustomerId");

                    b.HasIndex("RestaurantId", "StartTimeUtc", "EndTimeUtc");

                    b.ToTable("Reservations", (string)null);
                });

            modelBuilder.Entity("Restaurant.Domain.Entities.StaffUser", b =>
                {
                    b.Property<Guid>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTime>("CreatedAtUtc")
                        .HasColumnType("datetime2");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.Property<string>("Role")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("Username")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("Id");

                    b.HasIndex("Username")
                        .IsUnique();

                    b.ToTable("Users", (string)null);
                });

            modelBuilder.Entity("Restaurant.Domain.Entities.Reservation", b =>
                {
                    b.HasOne("Restaurant.Domain.Entities.Customer", null)
                        .WithMany()
                        .HasForeignKey("CustomerId")
                        .OnDelete(DeleteBehavior.SetNull);
                });
#pragma warning restore 612, 618
        }
    }
}
~~~

### File: frontend/package.json
~~~json
{
  "name": "restaurant-web",
  "version": "0.0.0",
  "scripts": {
    "ng": "ng",
    "start": "ng serve",
    "build": "ng build",
    "watch": "ng build --watch --configuration development",
    "test": "ng test"
  },
  "private": true,
  "packageManager": "npm@11.8.0",
  "dependencies": {
    "@angular/common": "^21.2.0",
    "@angular/compiler": "^21.2.0",
    "@angular/core": "^21.2.0",
    "@angular/forms": "^21.2.0",
    "@angular/platform-browser": "^21.2.0",
    "@angular/router": "^21.2.0",
    "rxjs": "~7.8.0",
    "tslib": "^2.3.0"
  },
  "devDependencies": {
    "@angular/build": "^21.2.3",
    "@angular/cli": "^21.2.3",
    "@angular/compiler-cli": "^21.2.0",
    "jsdom": "^28.0.0",
    "prettier": "^3.8.1",
    "typescript": "~5.9.2",
    "vitest": "^4.0.8"
  }
}
~~~

### File: frontend/src/app/app.config.ts
~~~ts
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { routes } from './app.routes';
import { authInterceptor } from './core/interceptors/auth.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideHttpClient(withInterceptors([authInterceptor]))
  ],
};
~~~

### File: frontend/src/app/app.routes.ts
~~~ts
import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { LoginPage } from './features/auth/login.page';
import { DashboardPage } from './features/dashboard/dashboard.page';
import { UnauthorizedPage } from './features/unauthorized/unauthorized.page';

export const routes: Routes = [
	{
		path: 'login',
		component: LoginPage
	},
	{
		path: 'dashboard',
		component: DashboardPage,
		canActivate: [authGuard]
	},
	{
		path: 'admin/users',
		component: DashboardPage,
		canActivate: [authGuard, roleGuard],
		data: {
			roles: ['Admin']
		}
	},
	{
		path: 'unauthorized',
		component: UnauthorizedPage
	},
	{
		path: '',
		pathMatch: 'full',
		redirectTo: 'dashboard'
	},
	{
		path: '**',
		redirectTo: 'dashboard'
	}
];
~~~

### File: frontend/src/app/app.ts
~~~ts
import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { NgIf } from '@angular/common';
import { AuthService } from './core/services/auth.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, NgIf],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  constructor(protected readonly authService: AuthService) {}

  protected logout(): void {
    this.authService.logout();
  }
}
~~~

### File: frontend/src/app/app.html
~~~html
<header class="topbar">
  <div class="brand">Restaurant Management</div>

  <nav>
    <a routerLink="/dashboard">Dashboard</a>
    <a routerLink="/admin/users" *ngIf="authService.role() === 'Admin'">User Management</a>
    <a routerLink="/login" *ngIf="!authService.isAuthenticated()">Login</a>
    <button type="button" (click)="logout()" *ngIf="authService.isAuthenticated()">Logout</button>
  </nav>
</header>

<main class="content">
  <router-outlet></router-outlet>
</main>
~~~

### File: frontend/src/app/app.scss
~~~scss
:host {
	display: block;
}

.topbar {
	background: #0f172a;
	color: #f8fafc;
	padding: 0.9rem 1.2rem;
	display: flex;
	justify-content: space-between;
	align-items: center;
}

.brand {
	font-size: 1rem;
	font-weight: 700;
}

nav {
	display: flex;
	align-items: center;
	gap: 0.8rem;
}

a,
button {
	color: #f8fafc;
	background: transparent;
	border: 0;
	text-decoration: none;
	cursor: pointer;
	font-weight: 600;
}

button {
	border: 1px solid #334155;
	padding: 0.3rem 0.6rem;
	border-radius: 6px;
}

.content {
	min-height: calc(100dvh - 58px);
	background: linear-gradient(160deg, #f8fafc 0%, #e2e8f0 100%);
	padding: 1.2rem;
}
~~~

### File: frontend/src/styles.scss
~~~scss
* {
	box-sizing: border-box;
}

html,
body {
	margin: 0;
	font-family: "Segoe UI", Tahoma, Geneva, Verdana, sans-serif;
	background: #f1f5f9;
}
/* You can add global styles to this file, and also import other style files */
~~~

### File: frontend/src/app/core/models/auth.models.ts
~~~ts
export type SubjectType = 'staff' | 'customer';

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAtUtc: string;
  role: string;
  subjectType: SubjectType;
}

export interface CurrentSession {
  accessToken: string;
  refreshToken: string;
  role: string;
  subjectType: SubjectType;
  subjectName: string;
}
~~~

### File: frontend/src/app/core/services/auth.service.ts
~~~ts
import { Injectable, computed, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, tap } from 'rxjs';
import { AuthResponse, CurrentSession } from '../models/auth.models';

interface JwtPayload {
  unique_name?: string;
  role?: string;
  subject_type?: 'staff' | 'customer';
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly storageKey = 'restaurant.session';
  private readonly apiBaseUrl = 'https://localhost:7180';
  private readonly sessionSignal = signal<CurrentSession | null>(this.loadSession());

  readonly session = this.sessionSignal.asReadonly();
  readonly isAuthenticated = computed(() => this.sessionSignal() !== null);
  readonly role = computed(() => this.sessionSignal()?.role ?? '');

  constructor(private readonly http: HttpClient) {}

  loginStaff(username: string, password: string): Observable<CurrentSession> {
    return this.http
      .post<AuthResponse>(`${this.apiBaseUrl}/api/auth/login`, { username, password })
      .pipe(map((response) => this.persistFromResponse(response)));
  }

  registerCustomer(email: string, password: string, fullName: string, phone?: string): Observable<CurrentSession> {
    return this.http
      .post<AuthResponse>(`${this.apiBaseUrl}/api/auth/register`, { email, password, fullName, phone })
      .pipe(map((response) => this.persistFromResponse(response)));
  }

  refresh(): Observable<CurrentSession> {
    const session = this.sessionSignal();
    if (!session) {
      throw new Error('No active session.');
    }

    return this.http
      .post<AuthResponse>(`${this.apiBaseUrl}/api/auth/refresh`, { refreshToken: session.refreshToken })
      .pipe(map((response) => this.persistFromResponse(response)));
  }

  logout(): void {
    localStorage.removeItem(this.storageKey);
    this.sessionSignal.set(null);
  }

  getAccessToken(): string | null {
    return this.sessionSignal()?.accessToken ?? null;
  }

  private persistFromResponse(response: AuthResponse): CurrentSession {
    const payload = this.decodeJwtPayload(response.accessToken);
    const session: CurrentSession = {
      accessToken: response.accessToken,
      refreshToken: response.refreshToken,
      role: response.role,
      subjectType: response.subjectType,
      subjectName: payload.unique_name ?? 'unknown'
    };

    localStorage.setItem(this.storageKey, JSON.stringify(session));
    this.sessionSignal.set(session);
    return session;
  }

  private loadSession(): CurrentSession | null {
    const raw = localStorage.getItem(this.storageKey);
    if (!raw) {
      return null;
    }

    try {
      return JSON.parse(raw) as CurrentSession;
    } catch {
      localStorage.removeItem(this.storageKey);
      return null;
    }
  }

  private decodeJwtPayload(token: string): JwtPayload {
    const parts = token.split('.');
    if (parts.length < 2) {
      return {};
    }

    const normalized = parts[1].replace(/-/g, '+').replace(/_/g, '/');
    const json = atob(normalized);
    return JSON.parse(json) as JwtPayload;
  }
}
~~~

### File: frontend/src/app/core/guards/auth.guard.ts
~~~ts
import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated()) {
    return true;
  }

  return router.createUrlTree(['/login']);
};
~~~

### File: frontend/src/app/core/guards/role.guard.ts
~~~ts
import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const roleGuard: CanActivateFn = (route) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const allowedRoles = (route.data?.['roles'] as string[] | undefined) ?? [];

  if (!authService.isAuthenticated()) {
    return router.createUrlTree(['/login']);
  }

  if (allowedRoles.length === 0 || allowedRoles.includes(authService.role())) {
    return true;
  }

  return router.createUrlTree(['/unauthorized']);
};
~~~

### File: frontend/src/app/core/interceptors/auth.interceptor.ts
~~~ts
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getAccessToken();

  if (!token) {
    return next(req);
  }

  const cloned = req.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`
    }
  });

  return next(cloned);
};
~~~

### File: frontend/src/app/features/auth/login.page.ts
~~~ts
import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <section class="card">
      <h1>Staff Login</h1>
      <p>Default seed user: admin / Admin123!</p>

      <form [formGroup]="form" (ngSubmit)="submit()">
        <label>
          Username
          <input type="text" formControlName="username" />
        </label>

        <label>
          Password
          <input type="password" formControlName="password" />
        </label>

        <button type="submit" [disabled]="form.invalid || loading()">Sign in</button>
      </form>

      <p class="error" *ngIf="error()">{{ error() }}</p>
    </section>
  `,
  styles: [
    `
      .card {
        max-width: 420px;
        margin: 6rem auto;
        padding: 1.5rem;
        border-radius: 12px;
        background: #ffffff;
        box-shadow: 0 16px 40px rgba(0, 0, 0, 0.08);
      }
      form {
        display: grid;
        gap: 1rem;
      }
      label {
        display: grid;
        gap: 0.4rem;
        font-weight: 600;
      }
      input {
        border: 1px solid #cbd5e1;
        border-radius: 8px;
        padding: 0.6rem 0.7rem;
      }
      button {
        background: #0f766e;
        color: #fff;
        border: 0;
        border-radius: 8px;
        padding: 0.7rem;
        font-weight: 700;
        cursor: pointer;
      }
      button:disabled {
        opacity: 0.6;
        cursor: not-allowed;
      }
      .error {
        color: #b91c1c;
      }
    `
  ]
})
export class LoginPage {
  protected readonly loading = signal(false);
  protected readonly error = signal('');
  protected readonly form;

  constructor(
    private readonly formBuilder: FormBuilder,
    private readonly authService: AuthService,
    private readonly router: Router
  ) {
    this.form = this.formBuilder.nonNullable.group({
      username: ['', [Validators.required]],
      password: ['', [Validators.required]]
    });
  }

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    const { username, password } = this.form.getRawValue();

    this.loading.set(true);
    this.error.set('');

    this.authService.loginStaff(username, password).subscribe({
      next: () => {
        this.loading.set(false);
        void this.router.navigate(['/dashboard']);
      },
      error: () => {
        this.loading.set(false);
        this.error.set('Login failed. Check your credentials.');
      }
    });
  }
}
~~~

### File: frontend/src/app/features/dashboard/dashboard.page.ts
~~~ts
import { Component, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [CommonModule],
  template: `
    <section class="layout">
      <h1>Operations Dashboard</h1>
      <p>Signed in as: <strong>{{ authService.session()?.subjectName }}</strong></p>
      <p>Role: <strong>{{ authService.role() }}</strong></p>
      <p>Subject type: <strong>{{ authService.session()?.subjectType }}</strong></p>
      <p class="hint">This is Sprint A baseline. Next modules: reservations, kitchen queue, and inventory.</p>

      <div class="chips">
        <span class="chip" *ngIf="isAdmin()">Admin: user management access enabled.</span>
        <span class="chip" *ngIf="!isAdmin()">Non-admin view. Restricted modules will be blocked by role guard.</span>
      </div>
    </section>
  `,
  styles: [
    `
      .layout {
        max-width: 920px;
        margin: 2rem auto;
        background: #ffffff;
        border-radius: 12px;
        padding: 1.5rem;
        box-shadow: 0 16px 40px rgba(0, 0, 0, 0.08);
      }
      .hint {
        color: #475569;
      }
      .chips {
        margin-top: 1rem;
      }
      .chip {
        display: inline-block;
        background: #e2e8f0;
        border-radius: 999px;
        padding: 0.45rem 0.8rem;
        font-weight: 600;
      }
    `
  ]
})
export class DashboardPage {
  protected readonly isAdmin = computed(() => this.authService.role() === 'Admin');

  constructor(protected readonly authService: AuthService) {}
}
~~~

### File: frontend/src/app/features/unauthorized/unauthorized.page.ts
~~~ts
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-unauthorized-page',
  standalone: true,
  imports: [RouterLink],
  template: `
    <section class="wrap">
      <h1>Access denied</h1>
      <p>Your role does not have permission for this page.</p>
      <a routerLink="/dashboard">Go to dashboard</a>
    </section>
  `,
  styles: [
    `
      .wrap {
        max-width: 620px;
        margin: 4rem auto;
        text-align: center;
      }
      a {
        color: #0f766e;
        font-weight: 700;
      }
    `
  ]
})
export class UnauthorizedPage {}
~~~

### File: docs/agents/README.md
~~~md
# Agent System

This folder contains the project execution agents requested for the 3-team model.

- `prompts/`: operational prompt definitions for each lead agent.
- `sops/`: execution SOPs and quality gates used by each team.

## Team Structure

1. Team 1: Platform and Backend
2. Team 2: Frontend UX
3. Team 3: QA, DevOps, Security
4. Cross-team: Code Review Orchestrator

## Sprint A Focus

- Auth and role management first.
- JWT access + refresh token flow.
- Admin-only staff user management.
- Single Angular app with role guards.
~~~

### File: docs/agents/prompts/agent-registry.md
~~~md
# Agent Registry

## Program-level agents

- Program-Orchestrator-Agent
- Architecture-Guardian-Agent
- Delivery-Control-Agent

## Team 1 (Platform/Backend)

- Team1-Lead-Agent
- Team1-Auth-Agent
- Team1-Reservation-Agent
- Team1-Email-Agent
- Team1-OrderKitchen-Agent
- Team1-Inventory-Agent
- Team1-BackgroundJobs-Agent

### Team 1 subagents

- Identity-Model-Subagent
- Token-Security-Subagent
- Authorization-Subagent
- Reservation-Concurrency-Subagent
- Confirmation-Flow-Subagent
- Staff-Reservation-Subagent
- Smtp-Adapter-Subagent
- Retry-Queue-Subagent
- Reminder-Scheduler-Subagent
- Ticket-Lifecycle-Subagent
- Polling-Endpoint-Subagent
- Daily-Usage-Subagent
- Manual-Adjustment-Subagent
- Expiry-Worker-Subagent
- Forecast-Worker-Subagent

## Team 2 (Frontend UX)

- Team2-Lead-Agent
- Team2-Core-App-Agent
- Admin-UX-Agent
- SuperAdmin-UX-Agent
- Kitchen-UX-Agent
- Waiter-UX-Agent
- Host-UX-Agent
- Customer-UX-Agent
- Team2-Shared-Design-Agent
- Team2-Contract-Compliance-Agent

### Team 2 subagents

- Route-Guard-Subagent
- Auth-Session-Subagent
- Polling-Framework-Subagent
- Component-Library-Subagent
- Validation-Error-Subagent

## Team 3 (QA, DevOps, Security)

- Team3-Lead-Agent
- Team3-QA-Agent
- Team3-DevOps-Agent
- Team3-Security-Agent
- Team3-Performance-Agent

### Team 3 subagents

- Unit-Integration-Subagent
- E2E-Flow-Subagent
- Regression-Matrix-Subagent
- CI-Backend-Subagent
- CI-Frontend-Subagent
- Environment-Secrets-Subagent
- Auth-Hardening-Subagent
- Dependency-SAST-Subagent
- Polling-Load-Subagent
- Reservation-Concurrency-Stress-Subagent

## Review organization

- CodeReview-Orchestrator-Agent
- Backend-Logic-Reviewer
- API-Contract-Reviewer
- Frontend-Reviewer
- Security-Reviewer
- Test-Coverage-Reviewer
~~~

### File: docs/agents/prompts/team1-backend-prompts.md
~~~md
# Team 1 Backend Prompts

## Team1-Auth-Agent

Objective: deliver staff login, customer register/login, refresh token flow, and admin-only staff management.

Constraints:
- Follow role matrix from project plan.
- Enforce deactivated account lockout.
- Keep endpoints stable and explicit.

Definition of done:
- `/api/auth/login`, `/api/auth/register`, `/api/auth/customer/login`, `/api/auth/refresh` implemented.
- `/api/users` GET/POST/PATCH admin-only.
- Unit tests for success and failure paths.

## Team1-Reservation-Agent

Objective: implement pending-confirmation reservation lifecycle with email confirmation token.

Definition of done:
- Reservation creation starts `PendingConfirmation`.
- Token expires in 30 minutes.
- Conflict returns HTTP 409.

## Team1-OrderKitchen-Agent

Objective: implement polling-friendly kitchen queue and order status lifecycle.

Definition of done:
- Queue endpoint optimized for frequent polling.
- Order status transitions validated.
~~~

### File: docs/agents/prompts/team2-frontend-prompts.md
~~~md
# Team 2 Frontend Prompts

## Team2-Core-App-Agent

Objective: establish single Angular app shell with JWT session, interceptor, route guards, and role-based navigation.

Definition of done:
- Login flow integrated with backend auth endpoints.
- Role guard blocks unauthorized routes.
- Polling service scaffolded for kitchen/table-map modules.

## Role UX agents

- Admin-UX-Agent: user-management screens only.
- SuperAdmin-UX-Agent: operations modules.
- Kitchen-UX-Agent: queue and end-of-day inventory review.
- Waiter-UX-Agent: orders and reservations.
- Host-UX-Agent: table map and reservations.
- Customer-UX-Agent: public menu, account, reservations.

Definition of done:
- Each role sees only allowed views.
- Shared component patterns used consistently.
- Polling intervals respected (3-5 seconds).
~~~

### File: docs/agents/prompts/team3-quality-prompts.md
~~~md
# Team 3 Quality Prompts

## Team3-QA-Agent

Objective: define and execute unit, integration, and E2E coverage for all MVP critical paths.

Critical flow:
1. Customer register/login
2. Reservation create + email confirm
3. Order lifecycle to served
4. End-of-day inventory adjustment

## Team3-DevOps-Agent

Objective: create backend/frontend CI with build, test, lint, and artifact publication.

## Team3-Security-Agent

Objective: validate role boundaries, token handling, and vulnerability gate compliance.

## Team3-Performance-Agent

Objective: validate polling overhead and reservation concurrency resilience.
~~~

### File: docs/agents/prompts/code-review-agent.md
~~~md
# Code Review Agent

Name: CodeReview-Orchestrator-Agent

Mode: Balanced

Rules:
- Block merge on critical and high severity defects.
- Warn on medium defects.
- Require targeted tests for behavior changes.
- Always verify role boundaries and authorization paths.

Review subagents:
- Backend-Logic-Reviewer
- API-Contract-Reviewer
- Frontend-Reviewer
- Security-Reviewer
- Test-Coverage-Reviewer

Required review checks:
1. Data and state integrity
2. Concurrency and idempotency behavior
3. Auth and role enforcement
4. Regression risk and test sufficiency
5. API backward compatibility
~~~

### File: docs/agents/sops/team-sop.md
~~~md
# Team Execution SOP

## Workflow

1. Pick sprint backlog item by dependency order.
2. Assign owning agent and supporting subagents.
3. Implement feature with tests.
4. Submit for code-review agent checks.
5. Merge only if review gates pass.

## Branching

- Feature branches per ticket.
- Merge to main only through PR and checks.

## Quality gates

- Build passes
- Tests pass
- Security scan passes
- Code review checks pass
~~~

### File: docs/agents/sops/review-sop.md
~~~md
# Review SOP

## Severity model

- Critical: security vulnerabilities, broken auth, data corruption risk.
- High: role leakage, incorrect business invariants, non-idempotent critical flows.
- Medium: maintainability concerns, missing non-critical tests.
- Low: style and readability suggestions.

## Merge decision

- Block on Critical and High.
- Allow Medium with warning and follow-up ticket.
- Allow Low with optional improvements.

## Mandatory checks

1. Auth endpoint correctness
2. Role policy enforcement
3. API status code semantics
4. Tests for changed behavior
5. No sensitive secrets in code
~~~
