using Restaurant.Domain.Services;

namespace Restaurant.Domain.Repositories;

public interface IReportingRepository
{
    Task<ReportingDailyKpis> GetDailyKpisAsync(Guid restaurantId, DateTime dayUtc, CancellationToken cancellationToken = default);
}
