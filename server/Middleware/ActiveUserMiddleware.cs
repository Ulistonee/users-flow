using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Server.Data;

namespace Server.Middleware;

public class ActiveUserMiddleware(RequestDelegate next)
{
    private static readonly PathString[] PublicPaths =
    [
        "/api/auth/register",
        "/api/auth/login",
        "/api/auth/confirm",
    ];

    public async Task InvokeAsync(HttpContext http, AppDbContext db)
    {
        var path = http.Request.Path;

        if (!path.StartsWithSegments("/api") || PublicPaths.Any(p => path.StartsWithSegments(p)))
        {
            await next(http);
            return;
        }

        var idValue = http.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isActive = Guid.TryParse(idValue, out var id)
            && await db.Users.AnyAsync(u => u.Id == id && !u.IsBlocked);

        if (!isActive)
        {
            await http.SignOutAsync();
            http.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        await next(http);
    }
}
