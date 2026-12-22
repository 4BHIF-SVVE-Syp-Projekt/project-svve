using System.Security.Claims;
using Backend.Auth;
using Backend.Data;
using Backend.Dtos;
using Backend.Services;

namespace Backend.Endpoints;

public static class BenutzerEndpoints
{
    public static RouteGroupBuilder MapBenutzerEndpoints(this IEndpointRouteBuilder app)
    {
        var gruppe = app.MapGroup("/api/users").WithTags("Benutzer").RequireAuthorization();

        gruppe.MapGet("/me", EigeneDaten);

        return gruppe;
    }

    private static async Task<IResult> EigeneDaten(
        ClaimsPrincipal angemeldet, SvveDbContext db, MonatsstatusService monatsstatus)
    {
        var benutzer = await db.Benutzer.FindAsync(angemeldet.BenutzerId());
        if (benutzer is null)
        {
            return Results.Unauthorized();
        }

        var kalender = await monatsstatus.FuerBenutzer(benutzer, monatsstatus.Heute.Year);
        return Results.Ok(new MeineDatenDto(BenutzerDto.Aus(benutzer), kalender));
    }
}
