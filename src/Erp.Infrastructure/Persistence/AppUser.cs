using Microsoft.AspNetCore.Identity;
namespace Erp.Infrastructure.Persistence;
public sealed class AppUser : IdentityUser { public Guid CompanyId { get; set; } }
