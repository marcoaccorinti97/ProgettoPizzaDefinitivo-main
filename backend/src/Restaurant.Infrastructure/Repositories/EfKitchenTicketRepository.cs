using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Repositories;

public sealed class EfKitchenTicketRepository : IKitchenTicketRepository
{
    private readonly AppDbContext _dbContext;

    public EfKitchenTicketRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<KitchenTicket>> GetQueueAsync(Guid restaurantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.KitchenTickets
            .AsNoTracking()
            .Where(x => x.RestaurantId == restaurantId)
            .Where(x => x.Status == KitchenTicketStatus.Pending || x.Status == KitchenTicketStatus.InProgress || x.Status == KitchenTicketStatus.Ready)
            .OrderBy(x => x.CreatedAtUtc)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<KitchenTicket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.KitchenTickets.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddAsync(KitchenTicket ticket, CancellationToken cancellationToken = default)
    {
        _dbContext.KitchenTickets.Add(ticket);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateStatusAsync(Guid id, KitchenTicketStatus status, CancellationToken cancellationToken = default)
    {
        var ticket = await _dbContext.KitchenTickets.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (ticket is null)
        {
            return false;
        }

        ticket.Status = status;
        ticket.UpdatedAtUtc = DateTime.UtcNow;
        ticket.CompletedAtUtc = status == KitchenTicketStatus.Completed ? DateTime.UtcNow : null;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
