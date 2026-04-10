using MTwoMResrvationSystem.Application.Features.Assets.Commands.CreateAsset;
using MTwoMResrvationSystem.Application.Features.Assets.Queries.GetAssets;
using MTwoMResrvationSystem.Domain.Entities;
using MTwoMResrvationSystem.Domain.Enums;
using MTwoMResrvationSystem.Domain.Exceptions;
using Xunit;

namespace MTwoMResrvationSystem.IntegrationTests;

public class AssetTests : IntegrationTestBase
{
    [Fact]
    public async Task CreateAsset_ShouldPersistWithAvailableStatus()
    {
        var id = await SendAsync(new CreateAssetCommand("Laptop", "SN-001", "Dev laptop"));

        var asset = await FindAsync<Asset>(id);

        Assert.NotNull(asset);
        Assert.Equal("Laptop", asset.Name);
        Assert.Equal("SN-001", asset.SerialNumber);
        Assert.Equal(AssetStatus.Available, asset.Status);
    }

    [Fact]
    public async Task CreateAsset_WithoutOptionalFields_ShouldPersist()
    {
        var id = await SendAsync(new CreateAssetCommand("Monitor", null, null));

        var asset = await FindAsync<Asset>(id);

        Assert.NotNull(asset);
        Assert.Null(asset.SerialNumber);
        Assert.Null(asset.Description);
        Assert.Equal(AssetStatus.Available, asset.Status);
    }

    [Fact]
    public async Task GetAssets_ShouldReturnAllCreatedAssets()
    {
        await SendAsync(new CreateAssetCommand("Laptop", "SN-001", null));
        await SendAsync(new CreateAssetCommand("Monitor", "SN-002", null));
        await SendAsync(new CreateAssetCommand("Keyboard", "SN-003", null));

        var assets = await SendAsync(new GetAssetsQuery());

        Assert.Equal(3, assets.Count);
    }

    [Fact]
    public void Asset_Checkout_ShouldTransitionToBorrowed()
    {
        var asset = Asset.Create("Laptop", null, null);

        asset.Checkout();

        Assert.Equal(AssetStatus.Borrowed, asset.Status);
    }

    [Fact]
    public void Asset_Checkout_WhenAlreadyBorrowed_ShouldThrow()
    {
        var asset = Asset.Create("Laptop", null, null);
        asset.Checkout();

        Assert.Throws<BusinessRuleException>(() => asset.Checkout());
    }

    [Fact]
    public void Asset_Checkout_WhenReserved_ShouldThrow()
    {
        var asset = Asset.Create("Laptop", null, null);
        asset.Reserve();

        Assert.Throws<BusinessRuleException>(() => asset.Checkout());
    }

    [Fact]
    public void Asset_Return_ShouldTransitionToAvailable()
    {
        var asset = Asset.Create("Laptop", null, null);
        asset.Checkout();

        asset.Return();

        Assert.Equal(AssetStatus.Available, asset.Status);
    }

    [Fact]
    public void Asset_Return_WhenNotBorrowed_ShouldThrow()
    {
        var asset = Asset.Create("Laptop", null, null);

        Assert.Throws<BusinessRuleException>(() => asset.Return());
    }

    [Fact]
    public void Asset_Reserve_ShouldTransitionToReserved()
    {
        var asset = Asset.Create("Laptop", null, null);

        asset.Reserve();

        Assert.Equal(AssetStatus.Reserved, asset.Status);
    }

    [Fact]
    public void Asset_Reserve_WhenBorrowed_ShouldThrow()
    {
        var asset = Asset.Create("Laptop", null, null);
        asset.Checkout();

        Assert.Throws<BusinessRuleException>(() => asset.Reserve());
    }

    [Fact]
    public void Asset_Reserve_WhenAlreadyReserved_ShouldThrow()
    {
        var asset = Asset.Create("Laptop", null, null);
        asset.Reserve();

        Assert.Throws<BusinessRuleException>(() => asset.Reserve());
    }

    [Fact]
    public void Asset_CancelReservation_ShouldTransitionToAvailable()
    {
        var asset = Asset.Create("Laptop", null, null);
        asset.Reserve();

        asset.CancelReservation();

        Assert.Equal(AssetStatus.Available, asset.Status);
    }

    [Fact]
    public void Asset_CancelReservation_WhenNotReserved_ShouldThrow()
    {
        var asset = Asset.Create("Laptop", null, null);

        Assert.Throws<BusinessRuleException>(() => asset.CancelReservation());
    }

    [Fact]
    public void Asset_CancelReservation_WhenBorrowed_ShouldThrow()
    {
        var asset = Asset.Create("Laptop", null, null);
        asset.Checkout();

        Assert.Throws<BusinessRuleException>(() => asset.CancelReservation());
    }
}
