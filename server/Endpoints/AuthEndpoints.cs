using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Server.Data;

namespace Server.Endpoints;

public record RegisterRequest(string Name, string Email, string Password);
public record LoginRequest(string Email, string Password);

public static class AuthEndpoints
{
    public static void MapAuth(this WebApplication app)
    {
        var g = app.MapGroup("/api/auth");

        g.MapPost("/register", async (RegisterRequest req, AppDbContext db, IPasswordHasher<User> hasher) =>
        {
            if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrEmpty(req.Password))
                return Results.BadRequest(new { message = "Заполните все поля" });

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = req.Name.Trim(),
                Email = req.Email.Trim().ToLowerInvariant(),
                ConfirmationToken = Guid.NewGuid(),
                RegisteredAt = DateTime.UtcNow,
            };
            user.PasswordHash = hasher.HashPassword(user, req.Password);
            db.Users.Add(user);

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
            {
                return Results.Conflict(new { message = "Этот e-mail уже зарегистрирован" });
            }

            return Results.Ok(new { message = "Регистрация прошла успешно. Проверьте почту." });
        });

        g.MapPost("/login", async (LoginRequest req, AppDbContext db, IPasswordHasher<User> hasher, HttpContext http) =>
        {
            var email = (req.Email ?? "").Trim().ToLowerInvariant();
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password ?? "") == PasswordVerificationResult.Failed)
                return Results.BadRequest(new { message = "Неверный e-mail или пароль" });
            if (user.IsBlocked)
                return Results.BadRequest(new { message = "Пользователь заблокирован" });

            user.LastLoginAt = DateTime.UtcNow;
            await db.SaveChangesAsync();

            var identity = new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())],
                CookieAuthenticationDefaults.AuthenticationScheme);
            await http.SignInAsync(new ClaimsPrincipal(identity));
            return Results.Ok();
        });

        g.MapPost("/logout", async (HttpContext http) =>
        {
            await http.SignOutAsync();
            return Results.Ok();
        }).RequireAuthorization();

        g.MapGet("/me", async (ClaimsPrincipal principal, AppDbContext db) =>
        {
            var id = Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await db.Users.FindAsync(id);
            return user is null ? Results.Unauthorized() : Results.Ok(new { user.Id, user.Name, user.Email });
        }).RequireAuthorization();
    }
}
