using Backend.Auth;
using Backend.Data;
using Backend.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Backend.Endpoints;

public static class AdminEndpoints
{
    public static RouteGroupBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var gruppe = app.MapGroup("/api/admin").WithTags("Admin").RequireAuthorization(Richtlinien.NurAdmin);

        gruppe.MapGet("/users", AlleBenutzer);

        return gruppe;
    }

    private static async Task<IResult> AlleBenutzer(SvveDbContext db)
    {
        var benutzer = await db.Benutzer.AsNoTracking().OrderBy(b => b.BenutzerID).ToListAsync();
        return Results.Ok(benutzer.Select(BenutzerDto.Aus));
    }
}
