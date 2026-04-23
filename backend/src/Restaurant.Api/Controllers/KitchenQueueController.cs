using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Api.Contracts.KitchenQueue;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;

namespace Restaurant.Api.Controllers;

[ApiController]
public sealed class KitchenQueueController : ControllerBase
{
    private readonly IKitchenTicketRepository _tickets;

    public KitchenQueueController(IKitchenTicketRepository tickets)
    {
        _tickets = tickets;
    }

    [HttpGet("api/restaurants/{restaurantId:guid}/kitchen/queue")]
    [Authorize(Roles = "Kitchen,SuperAdmin,Waiter,Host")]
    public async Task<ActionResult<IReadOnlyCollection<KitchenTicketResponse>>> GetQueue(
        Guid restaurantId,
        CancellationToken cancellationToken)
    {
        var tickets = await _tickets.GetQueueAsync(restaurantId, cancellationToken);
        var response = tickets
            .Select(x => new KitchenTicketResponse(
                x.Id,
                x.RestaurantId,
                x.ReservationId,
                x.Description,
                x.Status.ToString(),
                x.CreatedAtUtc,
                x.UpdatedAtUtc,
                x.CompletedAtUtc))
            .ToArray();

        return Ok(response);
    }

    [HttpPost("api/restaurants/{restaurantId:guid}/kitchen/tickets")]
    [Authorize(Roles = "Waiter,SuperAdmin,Host")]
    public async Task<ActionResult<KitchenTicketResponse>> CreateTicket(
        Guid restaurantId,
        [FromBody] CreateKitchenTicketRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Description))
        {
            return BadRequest(new { message = "Description is required." });
        }

        var ticket = new KitchenTicket
        {
            RestaurantId = restaurantId,
            ReservationId = request.ReservationId,
            Description = request.Description.Trim(),
            Status = KitchenTicketStatus.Pending
        };

        await _tickets.AddAsync(ticket, cancellationToken);

        return CreatedAtAction(
            nameof(GetQueue),
            new { restaurantId },
            new KitchenTicketResponse(
                ticket.Id,
                ticket.RestaurantId,
                ticket.ReservationId,
                ticket.Description,
                ticket.Status.ToString(),
                ticket.CreatedAtUtc,
                ticket.UpdatedAtUtc,
                ticket.CompletedAtUtc));
    }

    [HttpPatch("api/kitchen/tickets/{id:guid}/status")]
    [Authorize(Roles = "Kitchen,SuperAdmin")]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateKitchenTicketStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<KitchenTicketStatus>(request.Status, ignoreCase: true, out var parsedStatus))
        {
            return BadRequest(new { message = "Invalid status value." });
        }

        var updated = await _tickets.UpdateStatusAsync(id, parsedStatus, cancellationToken);
        if (!updated)
        {
            return NotFound();
        }

        return Ok(new { id, status = parsedStatus.ToString() });
    }
}
