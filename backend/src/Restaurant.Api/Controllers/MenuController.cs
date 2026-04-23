using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Api.Contracts.Menu;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Repositories;

namespace Restaurant.Api.Controllers;

[ApiController]
public sealed class MenuController : ControllerBase
{
    private readonly IMenuItemRepository _menuItems;

    public MenuController(IMenuItemRepository menuItems)
    {
        _menuItems = menuItems;
    }

    [HttpGet("api/restaurants/{restaurantId:guid}/menu")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyCollection<MenuItemResponse>>> GetPublicMenu(
        Guid restaurantId,
        CancellationToken cancellationToken)
    {
        var items = await _menuItems.GetAvailableByRestaurantAsync(restaurantId, cancellationToken);
        var response = items
            .Select(ToResponse)
            .ToArray();

        return Ok(response);
    }

    [HttpGet("api/restaurants/{restaurantId:guid}/menu/all")]
    [Authorize(Roles = "Kitchen,SuperAdmin,Waiter,Host")]
    public async Task<ActionResult<IReadOnlyCollection<MenuItemResponse>>> GetAllMenuItems(
        Guid restaurantId,
        CancellationToken cancellationToken)
    {
        var items = await _menuItems.GetAllByRestaurantAsync(restaurantId, cancellationToken);
        var response = items
            .Select(ToResponse)
            .ToArray();

        return Ok(response);
    }

    [HttpPost("api/restaurants/{restaurantId:guid}/menu-items")]
    [Authorize(Roles = "SuperAdmin,Kitchen")]
    public async Task<ActionResult<MenuItemResponse>> CreateMenuItem(
        Guid restaurantId,
        [FromBody] CreateMenuItemRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { message = "Name is required." });
        }

        if (request.Price <= 0)
        {
            return BadRequest(new { message = "Price must be greater than zero." });
        }

        var item = new MenuItem
        {
            RestaurantId = restaurantId,
            Name = request.Name.Trim(),
            Price = request.Price,
            IsAvailable = true
        };

        await _menuItems.AddAsync(item, cancellationToken);

        return CreatedAtAction(nameof(GetAllMenuItems), new { restaurantId }, ToResponse(item));
    }

    [HttpPatch("api/menu-items/{id:guid}/availability")]
    [Authorize(Roles = "Kitchen,SuperAdmin")]
    public async Task<IActionResult> UpdateAvailability(
        Guid id,
        [FromBody] UpdateMenuAvailabilityRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _menuItems.UpdateAvailabilityAsync(id, request.IsAvailable, cancellationToken);
        if (!updated)
        {
            return NotFound();
        }

        return Ok(new { id, isAvailable = request.IsAvailable });
    }

    private static MenuItemResponse ToResponse(MenuItem item)
    {
        return new MenuItemResponse(item.Id, item.RestaurantId, item.Name, item.Price, item.IsAvailable, item.UpdatedAtUtc);
    }
}
