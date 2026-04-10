using MTwoMResrvationSystem.Application.Common.Exceptions;
using MTwoMResrvationSystem.Application.Features.Assets.Commands.CreateAsset;
using MTwoMResrvationSystem.Application.Features.Loans.Commands.CheckoutAsset;
using MTwoMResrvationSystem.Application.Features.Reservations.Commands.CancelReservation;
using MTwoMResrvationSystem.Application.Features.Reservations.Commands.CreateReservation;
using MTwoMResrvationSystem.Domain.Entities;
using MTwoMResrvationSystem.Domain.Enums;
using MTwoMResrvationSystem.Domain.Exceptions;
using Xunit;

namespace MTwoMResrvationSystem.IntegrationTests;

public class ReservationTests : IntegrationTestBase
{
    private readonly DateTimeOffset _from = DateTimeOffset.UtcNow.AddDays(1);
    private readonly DateTimeOffset _until = DateTimeOffset.UtcNow.AddDays(5);

    [Fact]
    public async Task CreateReservation_ShouldPersistAndMarkAssetReserved()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", "SN-001", null));

        var reservationId = await SendAsync(new CreateReservationCommand(assetId, "alice@example.com", _from, _until));

        var reservation = await FindAsync<Reservation>(reservationId);
        var asset = await FindAsync<Asset>(assetId);

        Assert.NotNull(reservation);
        Assert.Equal(assetId, reservation.AssetId);
        Assert.Equal("alice@example.com", reservation.ReservedBy);
        Assert.Equal(ReservationStatus.Active, reservation.Status);
        Assert.Equal(_from, reservation.ReservedFrom);
        Assert.Equal(_until, reservation.ReservedUntil);

        Assert.NotNull(asset);
        Assert.Equal(AssetStatus.Reserved, asset.Status);
    }

    [Fact]
    public async Task CreateReservation_WhenAssetNotFound_ShouldThrowNotFoundException()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            SendAsync(new CreateReservationCommand(999, "alice@example.com", _from, _until)));
    }

    [Fact]
    public async Task CreateReservation_WhenAssetBorrowed_ShouldThrowBusinessRuleException()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", null, null));
        await SendAsync(new CheckoutAssetCommand(assetId, "alice@example.com", DateTimeOffset.UtcNow.AddDays(7)));

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            SendAsync(new CreateReservationCommand(assetId, "bob@example.com", _from, _until)));
    }

    [Fact]
    public async Task CreateReservation_WhenAssetAlreadyReserved_ShouldThrowBusinessRuleException()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", null, null));
        await SendAsync(new CreateReservationCommand(assetId, "alice@example.com", _from, _until));

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            SendAsync(new CreateReservationCommand(assetId, "bob@example.com", _from, _until)));
    }

    [Fact]
    public async Task CreateReservation_WhenReservedUntilBeforeReservedFrom_ShouldThrowValidationException()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", null, null));

        var invalidUntil = _from.AddDays(-1); // before from

        // FluentValidation catches this before domain logic runs
        await Assert.ThrowsAsync<ValidationException>(() =>
            SendAsync(new CreateReservationCommand(assetId, "alice@example.com", _from, invalidUntil)));
    }

    [Fact]
    public async Task CreateReservation_WhenReservedUntilEqualsReservedFrom_ShouldThrowValidationException()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", null, null));

        // FluentValidation catches this before domain logic runs
        await Assert.ThrowsAsync<ValidationException>(() =>
            SendAsync(new CreateReservationCommand(assetId, "alice@example.com", _from, _from)));
    }

    [Fact]
    public async Task CancelReservation_ShouldMarkCancelledAndAssetAvailable()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", null, null));
        var reservationId = await SendAsync(new CreateReservationCommand(assetId, "alice@example.com", _from, _until));

        await SendAsync(new CancelReservationCommand(reservationId));

        var reservation = await FindAsync<Reservation>(reservationId);
        var asset = await FindAsync<Asset>(assetId);

        Assert.NotNull(reservation);
        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);

        Assert.NotNull(asset);
        Assert.Equal(AssetStatus.Available, asset.Status);
    }

    [Fact]
    public async Task CancelReservation_WhenReservationNotFound_ShouldThrowNotFoundException()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            SendAsync(new CancelReservationCommand(999)));
    }

    [Fact]
    public async Task CancelReservation_WhenAlreadyCancelled_ShouldThrowBusinessRuleException()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", null, null));
        var reservationId = await SendAsync(new CreateReservationCommand(assetId, "alice@example.com", _from, _until));
        await SendAsync(new CancelReservationCommand(reservationId));

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            SendAsync(new CancelReservationCommand(reservationId)));
    }

    [Fact]
    public async Task CancelReservation_ShouldAllowRebookingAsset()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", null, null));
        var reservationId = await SendAsync(new CreateReservationCommand(assetId, "alice@example.com", _from, _until));
        await SendAsync(new CancelReservationCommand(reservationId));

        // Asset is available again — another user should be able to reserve it
        var newReservationId = await SendAsync(
            new CreateReservationCommand(assetId, "bob@example.com", _from, _until));

        var newReservation = await FindAsync<Reservation>(newReservationId);
        Assert.NotNull(newReservation);
        Assert.Equal(ReservationStatus.Active, newReservation.Status);
    }

    [Fact]
    public void Reservation_Create_WhenUntilBeforeFrom_ShouldThrow()
    {
        var from = DateTimeOffset.UtcNow.AddDays(5);
        var until = DateTimeOffset.UtcNow.AddDays(3);

        Assert.Throws<BusinessRuleException>(() =>
            Reservation.Create(1, "alice@example.com", from, until));
    }

    [Fact]
    public void Reservation_Cancel_WhenAlreadyCancelled_ShouldThrow()
    {
        var reservation = Reservation.Create(1, "alice@example.com", _from, _until);
        reservation.Cancel();

        Assert.Throws<BusinessRuleException>(() => reservation.Cancel());
    }
}
