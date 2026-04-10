using MTwoMResrvationSystem.Application.Features.Assets.Commands.CreateAsset;
using MTwoMResrvationSystem.Application.Features.Loans.Commands.CheckoutAsset;
using MTwoMResrvationSystem.Application.Features.Loans.Commands.ReturnAsset;
using MTwoMResrvationSystem.Application.Features.Loans.Queries.GetActiveLoans;
using MTwoMResrvationSystem.Domain.Entities;
using MTwoMResrvationSystem.Domain.Enums;
using MTwoMResrvationSystem.Domain.Exceptions;
using Xunit;

namespace MTwoMResrvationSystem.IntegrationTests;

public class LoanTests : IntegrationTestBase
{
    private readonly DateTimeOffset _dueDate = DateTimeOffset.UtcNow.AddDays(7);

    [Fact]
    public async Task Checkout_ShouldCreateLoanAndMarkAssetBorrowed()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", "SN-001", null));

        var loanId = await SendAsync(new CheckoutAssetCommand(assetId, "alice@example.com", _dueDate));

        var loan = await FindAsync<Loan>(loanId);
        var asset = await FindAsync<Asset>(assetId);

        Assert.NotNull(loan);
        Assert.Equal(assetId, loan.AssetId);
        Assert.Equal("alice@example.com", loan.BorrowedBy);
        Assert.Equal(LoanStatus.Active, loan.Status);
        Assert.Null(loan.ReturnedAt);

        Assert.NotNull(asset);
        Assert.Equal(AssetStatus.Borrowed, asset.Status);
    }

    [Fact]
    public async Task Checkout_WhenAssetNotFound_ShouldThrowNotFoundException()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            SendAsync(new CheckoutAssetCommand(999, "alice@example.com", _dueDate)));
    }

    [Fact]
    public async Task Checkout_WhenAssetAlreadyBorrowed_ShouldThrowBusinessRuleException()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", null, null));
        await SendAsync(new CheckoutAssetCommand(assetId, "alice@example.com", _dueDate));

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            SendAsync(new CheckoutAssetCommand(assetId, "bob@example.com", _dueDate)));
    }

    [Fact]
    public async Task Checkout_WhenAssetReserved_ShouldThrowBusinessRuleException()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", null, null));
        var from = DateTimeOffset.UtcNow.AddDays(1);
        var until = DateTimeOffset.UtcNow.AddDays(3);
        await SendAsync(new Application.Features.Reservations.Commands.CreateReservation.CreateReservationCommand(
            assetId, "alice@example.com", from, until));

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            SendAsync(new CheckoutAssetCommand(assetId, "bob@example.com", _dueDate)));
    }

    [Fact]
    public async Task Return_ShouldMarkLoanReturnedAndAssetAvailable()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", null, null));
        var loanId = await SendAsync(new CheckoutAssetCommand(assetId, "alice@example.com", _dueDate));

        await SendAsync(new ReturnAssetCommand(loanId));

        var loan = await FindAsync<Loan>(loanId);
        var asset = await FindAsync<Asset>(assetId);

        Assert.NotNull(loan);
        Assert.Equal(LoanStatus.Returned, loan.Status);
        Assert.NotNull(loan.ReturnedAt);

        Assert.NotNull(asset);
        Assert.Equal(AssetStatus.Available, asset.Status);
    }

    [Fact]
    public async Task Return_WhenLoanNotFound_ShouldThrowNotFoundException()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            SendAsync(new ReturnAssetCommand(999)));
    }

    [Fact]
    public async Task Return_WhenLoanAlreadyReturned_ShouldThrowBusinessRuleException()
    {
        var assetId = await SendAsync(new CreateAssetCommand("Laptop", null, null));
        var loanId = await SendAsync(new CheckoutAssetCommand(assetId, "alice@example.com", _dueDate));
        await SendAsync(new ReturnAssetCommand(loanId));

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            SendAsync(new ReturnAssetCommand(loanId)));
    }

    [Fact]
    public async Task GetActiveLoans_ShouldReturnOnlyActiveLoans()
    {
        var assetId1 = await SendAsync(new CreateAssetCommand("Laptop", null, null));
        var assetId2 = await SendAsync(new CreateAssetCommand("Monitor", null, null));
        var assetId3 = await SendAsync(new CreateAssetCommand("Keyboard", null, null));

        var loanId1 = await SendAsync(new CheckoutAssetCommand(assetId1, "alice@example.com", _dueDate));
        var loanId2 = await SendAsync(new CheckoutAssetCommand(assetId2, "bob@example.com", _dueDate));
        await SendAsync(new CheckoutAssetCommand(assetId3, "carol@example.com", _dueDate));

        // Return two of them
        await SendAsync(new ReturnAssetCommand(loanId1));
        await SendAsync(new ReturnAssetCommand(loanId2));

        var activeLoans = await SendAsync(new GetActiveLoansQuery());

        Assert.Single(activeLoans);
        Assert.Equal("carol@example.com", activeLoans[0].BorrowedBy);
    }

    [Fact]
    public void Loan_MarkAsReturned_WhenAlreadyReturned_ShouldThrow()
    {
        var loan = Loan.Create(1, "alice@example.com", _dueDate);
        loan.MarkAsReturned();

        Assert.Throws<BusinessRuleException>(() => loan.MarkAsReturned());
    }
}
