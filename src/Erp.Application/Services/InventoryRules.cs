namespace Erp.Application.Services;
public static class InventoryRules
{
    public static decimal ApplyDelta(decimal current, decimal delta)
    {
        if (current < 0) throw new ArgumentOutOfRangeException(nameof(current));
        if (current + delta < 0) throw new InvalidOperationException("Insufficient stock. Inventory cannot become negative.");
        return current + delta;
    }
    public static void ValidateTransfer(Guid from, Guid to, decimal quantity)
    {
        if (from == to) throw new ArgumentException("Source and destination warehouses must be different.");
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
    }
}
