using System.Text;
using Erp.Api.Middleware;
using Erp.Application.Abstractions;
using Erp.Infrastructure.Persistence;
using Erp.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
var builder=WebApplication.CreateBuilder(args);
var secret=builder.Configuration["Jwt:Secret"];
if(string.IsNullOrWhiteSpace(secret) || Encoding.UTF8.GetByteCount(secret)<32) throw new InvalidOperationException("Set Jwt__Secret to at least 32 random UTF-8 bytes.");
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantContext,TenantContext>();
builder.Services.AddDbContext<AppDbContext>(o=>o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentityCore<AppUser>(o=>{o.User.RequireUniqueEmail=true;o.Password.RequiredLength=12;o.Password.RequireDigit=true;o.Password.RequireUppercase=true;o.Password.RequireNonAlphanumeric=true;}).AddRoles<IdentityRole>().AddEntityFrameworkStores<AppDbContext>().AddSignInManager();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>o.TokenValidationParameters=new TokenValidationParameters{ValidateIssuer=true,ValidateAudience=true,ValidateLifetime=true,ValidateIssuerSigningKey=true,ValidIssuer=builder.Configuration["Jwt:Issuer"],ValidAudience=builder.Configuration["Jwt:Audience"],IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))});
builder.Services.AddAuthorization();builder.Services.AddControllers();builder.Services.AddOpenApi();builder.Services.AddScoped<InventoryService>();
var app=builder.Build();
if(app.Environment.IsDevelopment()) { using var scope=app.Services.CreateScope(); var db=scope.ServiceProvider.GetRequiredService<AppDbContext>(); await db.Database.EnsureCreatedAsync(); }
app.UseMiddleware<ExceptionMiddleware>();
if(app.Environment.IsDevelopment()){app.MapOpenApi();}
app.UseAuthentication();app.UseAuthorization();app.MapControllers();
app.MapGet("/health",()=>Results.Ok(new{status="healthy"}));
app.Run();
public partial class Program { }
