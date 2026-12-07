using System.Net;
using System.Text.Json;
namespace Erp.Api.Middleware;
public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try { await next(context); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Request failed");
            var status = ex switch { KeyNotFoundException => 404, UnauthorizedAccessException => 403, ArgumentException => 400, InvalidOperationException => 409, _ => 500 };
            context.Response.StatusCode = status; context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { title = status == 500 ? "Unexpected server error" : ex.Message, status }));
        }
    }
}
