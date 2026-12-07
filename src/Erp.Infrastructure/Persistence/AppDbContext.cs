using Erp.Application.Abstractions;
using Erp.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace Erp.Infrastructure.Persistence;
public sealed class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenant) : IdentityDbContext<AppUser>(options)
{
    public Guid CurrentCompanyId => tenant.CompanyId;
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<ProductCategory> Categories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<StockBalance> StockBalances => Set<StockBalance>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Company>().HasIndex(x => x.Slug).IsUnique();
        b.Entity<Product>().HasIndex(x => new { x.CompanyId, x.Sku }).IsUnique();
        b.Entity<Warehouse>().HasIndex(x => new { x.CompanyId, x.Code }).IsUnique();
        b.Entity<StockBalance>().HasIndex(x => new { x.CompanyId, x.WarehouseId, x.ProductId }).IsUnique();
        b.Entity<StockBalance>().Property(x => x.RowVersion).IsRowVersion();
        b.Entity<StockBalance>().Property(x => x.Quantity).HasPrecision(18, 3);
        b.Entity<StockMovement>().Property(x => x.QuantityDelta).HasPrecision(18, 3);
        b.Entity<StockMovement>().Property(x => x.BalanceAfter).HasPrecision(18, 3);
        b.Entity<Product>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        b.Entity<Product>().Property(x => x.CostPrice).HasPrecision(18, 2);
        b.Entity<Product>().Property(x => x.ReorderLevel).HasPrecision(18, 3);
        b.Entity<PurchaseOrder>().OwnsMany(x => x.Lines);
        b.Entity<SalesOrder>().OwnsMany(x => x.Lines);
        b.Entity<ProductCategory>().HasQueryFilter(x => x.CompanyId == CurrentCompanyId);
        b.Entity<Product>().HasQueryFilter(x => x.CompanyId == CurrentCompanyId);
        b.Entity<Warehouse>().HasQueryFilter(x => x.CompanyId == CurrentCompanyId);
        b.Entity<StockBalance>().HasQueryFilter(x => x.CompanyId == CurrentCompanyId);
        b.Entity<StockMovement>().HasQueryFilter(x => x.CompanyId == CurrentCompanyId);
        b.Entity<Supplier>().HasQueryFilter(x => x.CompanyId == CurrentCompanyId);
        b.Entity<Customer>().HasQueryFilter(x => x.CompanyId == CurrentCompanyId);
        b.Entity<PurchaseOrder>().HasQueryFilter(x => x.CompanyId == CurrentCompanyId);
        b.Entity<SalesOrder>().HasQueryFilter(x => x.CompanyId == CurrentCompanyId);
    }
    public override int SaveChanges()
    {
        StampTenant(); return base.SaveChanges();
    }
    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        StampTenant(); return base.SaveChangesAsync(ct);
    }
    private void StampTenant()
    {
        foreach (var entry in ChangeTracker.Entries<TenantEntity>())
        {
            if (entry.State == EntityState.Added) entry.Entity.CompanyId = CurrentCompanyId;
            else if (entry.State == EntityState.Modified && entry.Entity.CompanyId != CurrentCompanyId)
                throw new UnauthorizedAccessException("Cross-tenant writes are forbidden.");
        }
    }
}
