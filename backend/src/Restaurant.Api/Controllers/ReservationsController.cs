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
