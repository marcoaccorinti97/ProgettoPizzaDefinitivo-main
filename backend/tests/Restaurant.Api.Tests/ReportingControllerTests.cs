using Microsoft.AspNetCore.Mvc;
using Restaurant.Api.Contracts.Reporting;
using Restaurant.Api.Controllers;
using Restaurant.Domain.Repositories;
using Restaurant.Domain.Services;

namespace Restaurant.Api.Tests;

public class ReportingControllerTests
{
    [Fact]
    public async Task GetDailyKpis_ReturnsOkWithPayload()
    {
        var repository = new FakeReportingRepository();
        var controller = new ReportingController(repository);

        var restaurantId = Guid.NewGuid();
        var result = await controller.GetDailyKpis(restaurantId, new DateTime(2026, 4, 23), CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<DailyKpiResponse>(ok.Value);
        Assert.Equal(5, payload.ReservationsTotal);
        Assert.Equal(3, payload.ReservationsConfirmed);
        Assert.Equal(1, payload.ReservationsCancelled);
    }

    private sealed class FakeReportingRepository : IReportingRepository
    {
        public Task<ReportingDailyKpis> GetDailyKpisAsync(Guid restaurantId, DateTime dayUtc, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new ReportingDailyKpis(
                dayUtc.Date,
                5,
                3,
                1,
                7,
                10,
                8,
                2));
        }
    }
}
