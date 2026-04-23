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
        var normalizedUsername = request.Username?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(normalizedUsername))
        {
            return BadRequest(new { message = "Username is required." });
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
        {
            return BadRequest(new { message = "Password must be at least 8 characters." });
        }

        if (!Enum.IsDefined(request.Role))
        {
            return BadRequest(new { message = "Role is invalid." });
        }

        try
        {
            var user = new StaffUser
            {
                Username = normalizedUsername,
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
        if (!request.Role.HasValue && !request.IsActive.HasValue)
        {
            return BadRequest(new { message = "At least one field must be provided." });
        }

        if (request.Role.HasValue && !Enum.IsDefined(request.Role.Value))
        {
            return BadRequest(new { message = "Role is invalid." });
        }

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
