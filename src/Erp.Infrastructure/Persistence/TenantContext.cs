using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Erp.Application.Abstractions;
namespace Erp.Infrastructure.Persistence;
public sealed class TenantContext(IHttpContextAccessor accessor) : ITenantContext
{
    private ClaimsPrincipal? User => accessor.HttpContext?.User;
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;
    public Guid CompanyId => Guid.TryParse(User?.FindFirstValue("company_id"), out var id) ? id : Guid.Empty;
    public string UserId => User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
}
