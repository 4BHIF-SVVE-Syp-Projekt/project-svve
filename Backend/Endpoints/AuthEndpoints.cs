using Backend.Auth;
using Backend.Data;
using Backend.Dtos;
using Backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Backend.Endpoints;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var gruppe = app.MapGroup("/api/auth").WithTags("Auth");

        gruppe.MapPost("/login", Login).AllowAnonymous();

        return gruppe;
    }

    private static async Task<IResult> Login(
        LoginAnfrage anfrage,
        SvveDbContext db,
        IPasswordHasher<Benutzer> hasher,
        TokenService tokens)
    {
        if (string.IsNullOrWhiteSpace(anfrage.Benutzername) || string.IsNullOrEmpty(anfrage.Passwort))
        {
            return Results.Unauthorized();
        }

        var eingabe = anfrage.Benutzername.Trim();
        var benutzer = await db.Benutzer.SingleOrDefaultAsync(b => b.Benutzername == eingabe || b.Email == eingabe);

        if (benutzer?.PasswortHash is null ||
            hasher.VerifyHashedPassword(benutzer, benutzer.PasswortHash, anfrage.Passwort) == PasswordVerificationResult.Failed)
        {
            return Results.Unauthorized();
        }

        var (token, laeuftAbUm) = tokens.ErstelleToken(benutzer);
        return Results.Ok(new LoginAntwort(token, laeuftAbUm, BenutzerDto.Aus(benutzer)));
    }
}
