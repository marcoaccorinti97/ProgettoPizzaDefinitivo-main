using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Api.Contracts.KitchenQueue;
using Restaurant.Api.Controllers;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;

namespace Restaurant.Api.Tests;

public class KitchenQueueControllerTests
{
    [Fact]
    public async Task CreateTicket_ReturnsBadRequest_WhenDescriptionIsMissing()
    {
        var repository = new FakeKitchenTicketRepository();
        var controller = new KitchenQueueController(repository);

        var result = await controller.CreateTicket(
            Guid.NewGuid(),
            new CreateKitchenTicketRequest(null, "   "),
            CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequest.StatusCode);
        Assert.Empty(repository.StoredTickets);
    }

    [Fact]
    public async Task CreateTicket_ReturnsCreatedAndStoresPendingTicket()
    {
        var repository = new FakeKitchenTicketRepository();
        var controller = new KitchenQueueController(repository);
        var restaurantId = Guid.NewGuid();

        var result = await controller.CreateTicket(
            restaurantId,
            new CreateKitchenTicketRequest(null, "Pizza Margherita table 3"),
            CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var payload = Assert.IsType<KitchenTicketResponse>(created.Value);
        Assert.Equal("Pending", payload.Status);
        Assert.Equal(restaurantId, payload.RestaurantId);
        Assert.Single(repository.StoredTickets);
    }

    [Fact]
    public async Task UpdateStatus_ReturnsNotFound_WhenTicketDoesNotExist()
    {
        var repository = new FakeKitchenTicketRepository();
        var controller = new KitchenQueueController(repository);

        var result = await controller.UpdateStatus(
            Guid.NewGuid(),
            new UpdateKitchenTicketStatusRequest("Ready"),
            CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateStatus_ReturnsOk_WhenTicketExists()
    {
        var repository = new FakeKitchenTicketRepository();
        var controller = new KitchenQueueController(repository);

        var ticket = new KitchenTicket
        {
            Id = Guid.NewGuid(),
            RestaurantId = Guid.NewGuid(),
            Description = "Pasta Carbonara",
            Status = KitchenTicketStatus.Pending
        };

        await repository.AddAsync(ticket, CancellationToken.None);

        var result = await controller.UpdateStatus(
            ticket.Id,
            new UpdateKitchenTicketStatusRequest("InProgress"),
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, ok.StatusCode);

        var updated = await repository.GetByIdAsync(ticket.Id, CancellationToken.None);
        Assert.NotNull(updated);
        Assert.Equal(KitchenTicketStatus.InProgress, updated!.Status);
    }

    private sealed class FakeKitchenTicketRepository : IKitchenTicketRepository
    {
        public List<KitchenTicket> StoredTickets { get; } = [];

        public Task<IReadOnlyCollection<KitchenTicket>> GetQueueAsync(Guid restaurantId, CancellationToken cancellationToken = default)
        {
            IReadOnlyCollection<KitchenTicket> result = StoredTickets
                .Where(x => x.RestaurantId == restaurantId)
                .OrderBy(x => x.CreatedAtUtc)
                .ToArray();

            return Task.FromResult(result);
        }

        public Task<KitchenTicket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(StoredTickets.FirstOrDefault(x => x.Id == id));
        }

        public Task AddAsync(KitchenTicket ticket, CancellationToken cancellationToken = default)
        {
            StoredTickets.Add(ticket);
            return Task.CompletedTask;
        }

        public Task<bool> UpdateStatusAsync(Guid id, KitchenTicketStatus status, CancellationToken cancellationToken = default)
        {
            var ticket = StoredTickets.FirstOrDefault(x => x.Id == id);
            if (ticket is null)
            {
                return Task.FromResult(false);
            }

            ticket.Status = status;
            ticket.UpdatedAtUtc = DateTime.UtcNow;
            ticket.CompletedAtUtc = status == KitchenTicketStatus.Completed ? DateTime.UtcNow : null;
            return Task.FromResult(true);
        }
    }
}
