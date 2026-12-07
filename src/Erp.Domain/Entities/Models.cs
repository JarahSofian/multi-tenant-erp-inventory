namespace Erp.Domain.Entities;

public abstract class TenantEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
public sealed class Company { public Guid Id { get; set; } = Guid.NewGuid(); public string Name { get; set; } = ""; public string Slug { get; set; } = ""; public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow; }
public sealed class ProductCategory : TenantEntity { public string Name { get; set; } = ""; }
public sealed class Product : TenantEntity { public Guid CategoryId { get; set; } public string Sku { get; set; } = ""; public string Name { get; set; } = ""; public decimal UnitPrice { get; set; } public decimal CostPrice { get; set; } public decimal ReorderLevel { get; set; } public bool IsActive { get; set; } = true; }
public sealed class Warehouse : TenantEntity { public string Code { get; set; } = ""; public string Name { get; set; } = ""; public string Location { get; set; } = ""; }
public sealed class StockBalance : TenantEntity { public Guid WarehouseId { get; set; } public Guid ProductId { get; set; } public decimal Quantity { get; set; } public byte[] RowVersion { get; set; } = []; }
public sealed class StockMovement : TenantEntity { public Guid WarehouseId { get; set; } public Guid ProductId { get; set; } public string Operation { get; set; } = ""; public string Reference { get; set; } = ""; public decimal QuantityDelta { get; set; } public decimal BalanceAfter { get; set; } public string ActorUserId { get; set; } = ""; }
public sealed class Supplier : TenantEntity { public string Name { get; set; } = ""; public string Email { get; set; } = ""; public string Phone { get; set; } = ""; }
public sealed class Customer : TenantEntity { public string Name { get; set; } = ""; public string Email { get; set; } = ""; public string Phone { get; set; } = ""; }
public sealed class PurchaseOrder : TenantEntity { public Guid SupplierId { get; set; } public Guid WarehouseId { get; set; } public string Status { get; set; } = "Draft"; public List<PurchaseOrderLine> Lines { get; set; } = []; }
public sealed class PurchaseOrderLine { public Guid Id { get; set; } = Guid.NewGuid(); public Guid ProductId { get; set; } public decimal Quantity { get; set; } public decimal UnitCost { get; set; } }
public sealed class SalesOrder : TenantEntity { public Guid CustomerId { get; set; } public Guid WarehouseId { get; set; } public string Status { get; set; } = "Draft"; public List<SalesOrderLine> Lines { get; set; } = []; }
public sealed class SalesOrderLine { public Guid Id { get; set; } = Guid.NewGuid(); public Guid ProductId { get; set; } public decimal Quantity { get; set; } public decimal UnitPrice { get; set; } }
