namespace Erp.Application.DTOs;
public sealed record CreateProductRequest(Guid CategoryId, string Sku, string Name, decimal UnitPrice, decimal CostPrice, decimal ReorderLevel);
public sealed record CreateWarehouseRequest(string Code, string Name, string Location);
public sealed record CreatePartnerRequest(string Name, string Email, string Phone);
public sealed record OrderLineRequest(Guid ProductId, decimal Quantity, decimal UnitPrice);
public sealed record CreateOrderRequest(Guid PartyId, Guid WarehouseId, List<OrderLineRequest> Lines);
public sealed record TransferStockRequest(Guid ProductId, Guid FromWarehouseId, Guid ToWarehouseId, decimal Quantity, string Reference);
public sealed record ReceivePurchaseRequest(Guid PurchaseOrderId);
public sealed record FulfillSalesRequest(Guid SalesOrderId);
