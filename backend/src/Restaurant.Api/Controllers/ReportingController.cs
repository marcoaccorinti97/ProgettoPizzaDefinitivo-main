using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Api.Contracts.Reporting;
using Restaurant.Domain.Repositories;

namespace Restaurant.Api.Controllers;

[ApiController]
public sealed class ReportingController : ControllerBase
{
    private readonly IReportingRepository _reporting;

    public ReportingController(IReportingRepository reporting)
    {
        _reporting = reporting;
    }

    [HttpGet("api/restaurants/{restaurantId:guid}/reporting/kpis/daily")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<ActionResult<DailyKpiResponse>> GetDailyKpis(
        Guid restaurantId,
        [FromQuery] DateTime? dateUtc,
        CancellationToken cancellationToken)
    {
        var day = dateUtc ?? DateTime.UtcNow;
        var kpis = await _reporting.GetDailyKpisAsync(restaurantId, day, cancellationToken);

        return Ok(new DailyKpiResponse(
            kpis.ReportDateUtc,
            kpis.ReservationsTotal,
            kpis.ReservationsConfirmed,
            kpis.ReservationsCancelled,
            kpis.KitchenTicketsCompleted,
            kpis.MenuItemsTotal,
            kpis.MenuItemsAvailable,
            kpis.StockItemsLowStock));
    }
}
