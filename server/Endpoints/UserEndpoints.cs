using Microsoft.EntityFrameworkCore;
using Server.Data;

namespace Server.Endpoints;

public record IdsRequest(Guid[] Ids);

public static class UserEndpoints
{
    public static void MapUsers(this WebApplication app)
    {
        var g = app.MapGroup("/api/users").RequireAuthorization();

        g.MapGet("/", async (AppDbContext db) =>
        {
            var users = await db.Users
                .OrderBy(u => u.LastLoginAt == null)
                .ThenByDescending(u => u.LastLoginAt)
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    Status = u.IsBlocked ? "Blocked" : u.IsEmailConfirmed ? "Active" : "Unverified",
                    u.LastLoginAt,
                })
                .ToListAsync();
            return Results.Ok(users);
        });

        g.MapPost("/block", async (IdsRequest req, AppDbContext db) =>
        {
            var count = await db.Users
                .Where(u => req.Ids.Contains(u.Id))
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsBlocked, true));
            return Results.Ok(new { message = $"Заблокировано: {count}" });
        });

        g.MapPost("/unblock", async (IdsRequest req, AppDbContext db) =>
        {
            var count = await db.Users
                .Where(u => req.Ids.Contains(u.Id))
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsBlocked, false));
            return Results.Ok(new { message = $"Разблокировано: {count}" });
        });

        g.MapPost("/delete", async (IdsRequest req, AppDbContext db) =>
        {
            var count = await db.Users
                .Where(u => req.Ids.Contains(u.Id))
                .ExecuteDeleteAsync();
            return Results.Ok(new { message = $"Удалено: {count}" });
        });

        g.MapPost("/delete-unverified", async (AppDbContext db) =>
        {
            var count = await db.Users
                .Where(u => !u.IsBlocked && !u.IsEmailConfirmed)
                .ExecuteDeleteAsync();
            return Results.Ok(new { message = $"Удалено неподтверждённых: {count}" });
        });
    }
}
