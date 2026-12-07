using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Erp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
namespace Erp.Api.Controllers;
[ApiController,Route("api/account")]
public sealed class AccountController(UserManager<AppUser> users, RoleManager<IdentityRole> roles, AppDbContext db, IConfiguration config) : ControllerBase
{
    public sealed record RegisterRequest(string CompanyName,string Email,string Password);
    public sealed record LoginRequest(string Email,string Password);
    [HttpPost("register-company")]
    public async Task<IActionResult> Register(RegisterRequest r)
    {
        if (string.IsNullOrWhiteSpace(r.CompanyName) || string.IsNullOrWhiteSpace(r.Email) || r.Password.Length < 12) return BadRequest("Company, email and a password of at least 12 characters are required.");
        var slug = string.Concat(r.CompanyName.ToLowerInvariant().Where(char.IsLetterOrDigit));
        if (await db.Companies.IgnoreQueryFilters().AnyAsync(x=>x.Slug==slug)) return Conflict("Company name is already registered.");
        var company = new Erp.Domain.Entities.Company { Name=r.CompanyName.Trim(), Slug=slug };
        db.Companies.Add(company); await db.SaveChangesAsync();
        foreach(var role in new[]{"Admin","Manager","Employee"}) if(!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
        var user = new AppUser { UserName=r.Email,Email=r.Email,CompanyId=company.Id,EmailConfirmed=false };
        var result = await users.CreateAsync(user,r.Password);
        if(!result.Succeeded){ db.Companies.Remove(company); await db.SaveChangesAsync(); return BadRequest(result.Errors.Select(e=>e.Description)); }
        await users.AddToRoleAsync(user,"Admin");
        return Ok(new { company.Id,company.Name,Message="Company registered. Sign in to receive a JWT." });
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest r)
    {
        var user=await users.FindByEmailAsync(r.Email);
        if(user is null || !await users.CheckPasswordAsync(user,r.Password)) return Unauthorized();
        var claims=new List<Claim>{new(JwtRegisteredClaimNames.Sub,user.Id),new(ClaimTypes.NameIdentifier,user.Id),new(ClaimTypes.Email,user.Email??""),new("company_id",user.CompanyId.ToString())};
        claims.AddRange((await users.GetRolesAsync(user)).Select(x=>new Claim(ClaimTypes.Role,x)));
        var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Secret"]!));
        var token=new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],claims,expires:DateTime.UtcNow.AddHours(4),signingCredentials:new SigningCredentials(key,SecurityAlgorithms.HmacSha256));
        return Ok(new {accessToken=new JwtSecurityTokenHandler().WriteToken(token),expiresAtUtc=token.ValidTo});
    }
}
