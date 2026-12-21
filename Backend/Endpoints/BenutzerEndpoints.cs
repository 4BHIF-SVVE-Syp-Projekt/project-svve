using System.Security.Claims;
using Backend.Auth;
using Backend.Data;
using Backend.Dtos;

namespace Backend.Endpoints;

public static class BenutzerEndpoints
{
    public static RouteGroupBuilder MapBenutzerEndpoints(this IEndpointRouteBuilder app)
    {
        var gruppe = app.MapGroup("/api/users").WithTags("Benutzer").RequireAuthorization();

        gruppe.MapGet("/me", EigeneDaten);

        return gruppe;
    }

    private static async Task<IResult> EigeneDaten(ClaimsPrincipal angemeldet, SvveDbContext db)
    {
        var benutzer = await db.Benutzer.FindAsync(angemeldet.BenutzerId());
        return benutzer is null ? Results.Unauthorized() : Results.Ok(BenutzerDto.Aus(benutzer));
    }
}
