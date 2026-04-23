using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Restaurant.Api.Contracts.Reservations;
using Restaurant.Api.Controllers;
using Restaurant.Api.Options;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;
using Restaurant.Domain.Repositories;
using Restaurant.Domain.Services;

namespace Restaurant.Api.Tests;

public class UnitTest1
{
    [Fact]
    public async Task CreateReservation_ReturnsBadRequest_WhenPartySizeIsInvalid()
    {
        var repository = new FakeReservationRepository();
        var emailService = new FakeEmailService();
        var controller = BuildController(repository, emailService);

        var result = await controller.CreateReservation(
            Guid.NewGuid(),
            new CreateReservationRequest(0, DateTime.UtcNow.AddHours(2), 90, "customer@example.com"),
            CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequest.StatusCode);
        Assert.Empty(repository.AddedReservations);
        Assert.Equal(0, emailService.SentCount);
    }

    [Fact]
    public async Task CreateReservation_ReturnsConflict_WhenCapacityExceeded()
    {
        var repository = new FakeReservationRepository { OverlappingUsedSeats = 39 };
        var emailService = new FakeEmailService();
        var controller = BuildController(repository, emailService, new ReservationOptions { MaxSeatsPerSlot = 40 });

        var result = await controller.CreateReservation(
            Guid.NewGuid(),
            new CreateReservationRequest(2, DateTime.UtcNow.AddHours(3), 120, "customer@example.com"),
            CancellationToken.None);

        var conflict = Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status409Conflict, conflict.StatusCode);
        Assert.Empty(repository.AddedReservations);
        Assert.Equal(0, emailService.SentCount);
    }

    [Fact]
    public async Task CreateReservation_CreatesPendingReservation_AndSendsEmail()
    {
        var repository = new FakeReservationRepository();
        var emailService = new FakeEmailService();
        var controller = BuildController(repository, emailService);

        var customerId = Guid.NewGuid();
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim("subject_type", "customer"),
                    new Claim(JwtRegisteredClaimNames.Sub, customerId.ToString()),
                    new Claim(JwtRegisteredClaimNames.UniqueName, "auth-customer@example.com")
                ],
                "TestAuth"))
            }
        };

        var now = DateTime.UtcNow;
        var result = await controller.CreateReservation(
            Guid.NewGuid(),
            new CreateReservationRequest(4, now.AddHours(4), 60, "request-email@example.com"),
            CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var payload = Assert.IsType<ReservationResponse>(created.Value);
        Assert.Equal("PendingConfirmation", payload.Status);

        var stored = Assert.Single(repository.AddedReservations);
        Assert.Equal(ReservationStatus.PendingConfirmation, stored.Status);
        Assert.Equal(customerId, stored.CustomerId);
        Assert.Equal("auth-customer@example.com", stored.CustomerEmail);
        Assert.True(stored.ConfirmationToken.HasValue);
        Assert.NotEqual(Guid.Empty, stored.ConfirmationToken.Value);

        Assert.Equal(1, emailService.SentCount);
        Assert.Equal("auth-customer@example.com", emailService.LastToEmail);
        Assert.Equal(stored.ConfirmationToken!.Value, emailService.LastToken);
    }

    [Fact]
    public async Task Confirm_ReturnsNotFound_WhenTokenDoesNotExist()
    {
        var repository = new FakeReservationRepository();
        var emailService = new FakeEmailService();
        var controller = BuildController(repository, emailService);

        var result = await controller.Confirm(Guid.NewGuid(), CancellationToken.None);

        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFound.StatusCode);
    }

    [Fact]
    public async Task Confirm_ReturnsGone_WhenTokenIsExpired()
    {
        var repository = new FakeReservationRepository();
        var emailService = new FakeEmailService();
        var controller = BuildController(repository, emailService);

        var reservation = new Reservation
        {
            Id = Guid.NewGuid(),
            RestaurantId = Guid.NewGuid(),
            CustomerEmail = "expired@example.com",
            PartySize = 2,
            StartTimeUtc = DateTime.UtcNow.AddHours(1),
            EndTimeUtc = DateTime.UtcNow.AddHours(2),
            Status = ReservationStatus.PendingConfirmation,
            ConfirmationToken = Guid.NewGuid(),
            ConfirmationTokenExpiresAtUtc = DateTime.UtcNow.AddMinutes(-1)
        };
        repository.SeedReservation(reservation);

        var result = await controller.Confirm(reservation.ConfirmationToken!.Value, CancellationToken.None);

        var gone = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status410Gone, gone.StatusCode);
        Assert.DoesNotContain(reservation.Id, repository.ConfirmedReservationIds);
    }

    [Fact]
    public async Task Confirm_ReturnsOkAndMarksReservationConfirmed_WhenTokenIsValid()
    {
        var repository = new FakeReservationRepository();
        var emailService = new FakeEmailService();
        var controller = BuildController(repository, emailService);

        var reservation = new Reservation
        {
            Id = Guid.NewGuid(),
            RestaurantId = Guid.NewGuid(),
            CustomerEmail = "confirm@example.com",
            PartySize = 3,
            StartTimeUtc = DateTime.UtcNow.AddHours(2),
            EndTimeUtc = DateTime.UtcNow.AddHours(3),
            Status = ReservationStatus.PendingConfirmation,
            ConfirmationToken = Guid.NewGuid(),
            ConfirmationTokenExpiresAtUtc = DateTime.UtcNow.AddMinutes(20)
        };
        repository.SeedReservation(reservation);

        var result = await controller.Confirm(reservation.ConfirmationToken!.Value, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status200OK, ok.StatusCode);

        var payload = Assert.IsType<ReservationConfirmationResponse>(ok.Value);
        Assert.Equal(reservation.Id, payload.ReservationId);
        Assert.Equal(ReservationStatus.Confirmed.ToString(), payload.Status);
        Assert.Contains(reservation.Id, repository.ConfirmedReservationIds);
    }

    private static ReservationsController BuildController(
        IReservationRepository repository,
        IEmailService emailService,
        ReservationOptions? options = null)
    {
        var controller = new ReservationsController(
            repository,
            emailService,
            Microsoft.Extensions.Options.Options.Create(options ?? new ReservationOptions()));

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity())
            }
        };

        return controller;
    }

    private sealed class FakeReservationRepository : IReservationRepository
    {
        public int OverlappingUsedSeats { get; set; }
        public List<Reservation> AddedReservations { get; } = [];
        public List<Guid> ConfirmedReservationIds { get; } = [];

        private readonly Dictionary<Guid, Reservation> _reservationsById = [];
        private readonly Dictionary<Guid, Reservation> _reservationsByToken = [];

        public void SeedReservation(Reservation reservation)
        {
            _reservationsById[reservation.Id] = reservation;
            if (reservation.ConfirmationToken.HasValue)
            {
                _reservationsByToken[reservation.ConfirmationToken.Value] = reservation;
            }
        }

        public Task<int> GetOverlappingActiveSeatUsageAsync(
            Guid restaurantId,
            DateTime startTimeUtc,
            DateTime endTimeUtc,
            CancellationToken cancellationToken = default) => Task.FromResult(OverlappingUsedSeats);

        public Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
        {
            if (reservation.Id == Guid.Empty)
            {
                reservation.Id = Guid.NewGuid();
            }

            AddedReservations.Add(reservation);
            SeedReservation(reservation);
            return Task.CompletedTask;
        }

        public Task<Reservation?> GetByConfirmationTokenAsync(Guid token, CancellationToken cancellationToken = default)
        {
            _reservationsByToken.TryGetValue(token, out var reservation);
            return Task.FromResult<Reservation?>(reservation);
        }

        public Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _reservationsById.TryGetValue(id, out var reservation);
            return Task.FromResult<Reservation?>(reservation);
        }

        public Task<IReadOnlyCollection<Reservation>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyCollection<Reservation>>([]);

        public Task<bool> ConfirmAsync(Guid reservationId, CancellationToken cancellationToken = default)
        {
            if (!_reservationsById.TryGetValue(reservationId, out var reservation))
            {
                return Task.FromResult(false);
            }

            reservation.Status = ReservationStatus.Confirmed;
            ConfirmedReservationIds.Add(reservationId);
            return Task.FromResult(true);
        }

        public Task<bool> CancelAsync(Guid reservationId, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);

        public Task<int> CancelExpiredPendingAsync(DateTime utcNow, CancellationToken cancellationToken = default) =>
            Task.FromResult(0);
    }

    private sealed class FakeEmailService : IEmailService
    {
        public int SentCount { get; private set; }
        public string? LastToEmail { get; private set; }
        public Guid LastToken { get; private set; }

        public Task SendReservationConfirmationAsync(string toEmail, Guid confirmationToken, CancellationToken cancellationToken = default)
        {
            SentCount++;
            LastToEmail = toEmail;
            LastToken = confirmationToken;
            return Task.CompletedTask;
        }
    }
}
