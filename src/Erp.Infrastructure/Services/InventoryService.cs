using Erp.Application.Abstractions;
using Erp.Application.DTOs;
using Erp.Application.Services;
using Erp.Domain.Entities;
using Erp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace Erp.Infrastructure.Services;
public sealed class InventoryService(AppDbContext db, ITenantContext tenant)
{
    public async Task ReceivePurchaseAsync(Guid orderId, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var order = await db.PurchaseOrders.Include(x => x.Lines).SingleOrDefaultAsync(x => x.Id == orderId, ct) ?? throw new KeyNotFoundException("Purchase order not found.");
        if (order.Status is not ("Draft" or "Approved")) throw new InvalidOperationException("Purchase order cannot be received in its current state.");
        if (!await db.Warehouses.AnyAsync(x => x.Id == order.WarehouseId, ct)) throw new KeyNotFoundException("Warehouse not found.");
        foreach (var line in order.Lines)
        {
            if (line.Quantity <= 0 || !await db.Products.AnyAsync(x => x.Id == line.ProductId, ct)) throw new InvalidOperationException("Invalid purchase line.");
            var balance = await db.StockBalances.SingleOrDefaultAsync(x => x.WarehouseId == order.WarehouseId && x.ProductId == line.ProductId, ct);
            if (balance is null) { balance = new StockBalance { WarehouseId = order.WarehouseId, ProductId = line.ProductId, Quantity = line.Quantity }; db.StockBalances.Add(balance); }
            else balance.Quantity += line.Quantity;
            db.StockMovements.Add(new StockMovement { WarehouseId = order.WarehouseId, ProductId = line.ProductId, Operation = "PurchaseReceived", Reference = order.Id.ToString(), QuantityDelta = line.Quantity, BalanceAfter = balance.Quantity, ActorUserId = tenant.UserId });
        }
        order.Status = "Received"; await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
    }
    public async Task FulfillSalesAsync(Guid orderId, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var order = await db.SalesOrders.Include(x => x.Lines).SingleOrDefaultAsync(x => x.Id == orderId, ct) ?? throw new KeyNotFoundException("Sales order not found.");
        if (order.Status is not ("Draft" or "Confirmed")) throw new InvalidOperationException("Sales order cannot be fulfilled in its current state.");
        foreach (var line in order.Lines)
        {
            if (line.Quantity <= 0) throw new InvalidOperationException("Sales quantity must be positive.");
            var balance = await db.StockBalances.SingleOrDefaultAsync(x => x.WarehouseId == order.WarehouseId && x.ProductId == line.ProductId, ct) ?? throw new InvalidOperationException("Insufficient stock.");
            balance.Quantity = InventoryRules.ApplyDelta(balance.Quantity, -line.Quantity);
            db.StockMovements.Add(new StockMovement { WarehouseId = order.WarehouseId, ProductId = line.ProductId, Operation = "SalesFulfilled", Reference = order.Id.ToString(), QuantityDelta = -line.Quantity, BalanceAfter = balance.Quantity, ActorUserId = tenant.UserId });
        }
        order.Status = "Fulfilled"; await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
    }
    public async Task TransferAsync(TransferStockRequest request, CancellationToken ct)
    {
        InventoryRules.ValidateTransfer(request.FromWarehouseId, request.ToWarehouseId, request.Quantity);
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        if (!await db.Warehouses.AnyAsync(x => x.Id == request.FromWarehouseId, ct) || !await db.Warehouses.AnyAsync(x => x.Id == request.ToWarehouseId, ct)) throw new KeyNotFoundException("Warehouse not found.");
        var source = await db.StockBalances.SingleOrDefaultAsync(x => x.WarehouseId == request.FromWarehouseId && x.ProductId == request.ProductId, ct) ?? throw new InvalidOperationException("Insufficient stock.");
        source.Quantity = InventoryRules.ApplyDelta(source.Quantity, -request.Quantity);
        var destination = await db.StockBalances.SingleOrDefaultAsync(x => x.WarehouseId == request.ToWarehouseId && x.ProductId == request.ProductId, ct);
        if (destination is null) { destination = new StockBalance { WarehouseId = request.ToWarehouseId, ProductId = request.ProductId, Quantity = request.Quantity }; db.StockBalances.Add(destination); } else destination.Quantity += request.Quantity;
        db.StockMovements.Add(new StockMovement { WarehouseId = source.WarehouseId, ProductId = request.ProductId, Operation = "TransferOut", Reference = request.Reference, QuantityDelta = -request.Quantity, BalanceAfter = source.Quantity, ActorUserId = tenant.UserId });
        db.StockMovements.Add(new StockMovement { WarehouseId = destination.WarehouseId, ProductId = request.ProductId, Operation = "TransferIn", Reference = request.Reference, QuantityDelta = request.Quantity, BalanceAfter = destination.Quantity, ActorUserId = tenant.UserId });
        await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
    }
}
