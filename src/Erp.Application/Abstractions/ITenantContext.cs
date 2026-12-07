namespace Erp.Application.Abstractions;
public interface ITenantContext { Guid CompanyId { get; } string UserId { get; } bool IsAuthenticated { get; } }
