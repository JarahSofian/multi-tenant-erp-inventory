using Erp.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace Erp.Infrastructure.Persistence;
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private sealed class DesignTenant : ITenantContext { public Guid CompanyId => Guid.Empty; public string UserId => "design-time"; public bool IsAuthenticated => false; }
    public AppDbContext CreateDbContext(string[] args)
    {
        var cs=Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") ?? "Server=localhost;Database=MultiTenantErp;Trusted_Connection=True;TrustServerCertificate=True";
        var options=new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(cs).Options;
        return new AppDbContext(options,new DesignTenant());
    }
}
