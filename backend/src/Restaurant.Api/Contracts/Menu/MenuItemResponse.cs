namespace Restaurant.Api.Contracts.Menu;

public sealed record MenuItemResponse(
    Guid Id,
    Guid RestaurantId,
    string Name,
    decimal Price,
    bool IsAvailable,
    DateTime UpdatedAtUtc);
