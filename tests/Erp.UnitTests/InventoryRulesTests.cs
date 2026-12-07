using Erp.Application.Services;
namespace Erp.UnitTests;
public sealed class InventoryRulesTests
{
    [Fact] public void ApplyingReceiptIncreasesBalance() => Assert.Equal(17m,InventoryRules.ApplyDelta(10m,7m));
    [Fact] public void SaleAtAvailableQuantityCanReachZero() => Assert.Equal(0m,InventoryRules.ApplyDelta(8m,-8m));
    [Fact] public void SaleBeyondAvailableQuantityIsRejected() => Assert.Throws<InvalidOperationException>(()=>InventoryRules.ApplyDelta(3m,-4m));
    [Fact] public void TransferRequiresDifferentWarehouses() => Assert.Throws<ArgumentException>(()=>InventoryRules.ValidateTransfer(Guid.NewGuid(),Guid.Empty,1m));
    [Fact] public void TransferRequiresPositiveQuantity() => Assert.Throws<ArgumentOutOfRangeException>(()=>InventoryRules.ValidateTransfer(Guid.NewGuid(),Guid.NewGuid(),0m));
}
