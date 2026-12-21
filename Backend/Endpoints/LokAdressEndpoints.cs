using Backend.Auth;
using Backend.Data;
using Backend.Dtos;
using Backend.Services;
using static Backend.Data.Configurations.BenutzerConfiguration;

namespace Backend.Endpoints;

public static class LokAdressEndpoints
{
    public static RouteGroupBuilder MapLokAdressEndpoints(this IEndpointRouteBuilder app)
    {
        var gruppe = app.MapGroup("/api/admin").WithTags("LOK-Adressen").RequireAuthorization(Richtlinien.NurAdmin);

        gruppe.MapGet("/lok-adressen", Uebersicht);
        gruppe.MapGet("/lok-adressen/naechster-freier", NaechsterFreier);
        gruppe.MapPost("/users/{id:int}/lok-adressen", Vergeben);

        return gruppe;
    }

    private static async Task<IResult> Uebersicht(
        LokAdressService lokAdressen,
        int start = LokAdresseMinimum,
        int ende = LokAdresseMaximum,
        int schritt = LokAdressService.StandardSchritt)
    {
        var fehler = LokAdressService.PruefeUebersicht(start, ende, schritt);
        if (fehler.Count > 0)
        {
            return Results.ValidationProblem(fehler);
        }

        return Results.Ok(await lokAdressen.Uebersicht(start, ende, schritt));
    }

    private static async Task<IResult> NaechsterFreier(
        LokAdressService lokAdressen,
        int groesse = LokAdressService.StandardSchritt)
    {
        if (groesse < 1 || groesse > LokAdresseMaximum)
        {
            return GroesseUngueltig();
        }

        var block = await lokAdressen.NaechsterFreierBlock(groesse, null);
        return block is null
            ? KeinFreierBlock(groesse)
            : Results.Ok(new { block.Value.Von, block.Value.Bis });
    }

    private static async Task<IResult> Vergeben(
        int id,
        LokVergabeAnfrage anfrage,
        SvveDbContext db,
        LokAdressService lokAdressen)
    {
        var benutzer = await db.Benutzer.FindAsync(id);
        if (benutzer is null)
        {
            return Results.Problem(title: $"Benutzer {id} wurde nicht gefunden.", statusCode: StatusCodes.Status404NotFound);
        }

        if (anfrage.Groesse is not null && (anfrage.Von is not null || anfrage.Bis is not null))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["lokAdressen"] = ["Entweder von/bis oder groesse angeben, nicht beides."]
            });
        }

        int von, bis;

        if (anfrage.Von is not null || anfrage.Bis is not null)
        {
            var pruefung = new BenutzerValidierung();
            pruefung.PruefeLokAdressen(anfrage.Von, anfrage.Bis);
            if (pruefung.HatFehler)
            {
                return Results.ValidationProblem(pruefung.Fehler);
            }

            (von, bis) = (anfrage.Von!.Value, anfrage.Bis!.Value);

            var ueberschneidung = await lokAdressen.SucheUeberschneidung(von, bis, id);
            if (ueberschneidung is not null)
            {
                return Results.Problem(
                    title: BenutzerKonflikte.UeberschneidungsMeldung(von, bis, ueberschneidung),
                    statusCode: StatusCodes.Status409Conflict);
            }
        }
        else
        {
            var groesse = anfrage.Groesse ?? LokAdressService.StandardSchritt;
            if (groesse < 1 || groesse > LokAdresseMaximum)
            {
                return GroesseUngueltig();
            }

            var block = await lokAdressen.NaechsterFreierBlock(groesse, id);
            if (block is null)
            {
                return KeinFreierBlock(groesse);
            }

            (von, bis) = block.Value;
        }

        benutzer.LokAdresseVon = von;
        benutzer.LokAdresseBis = bis;
        await db.SaveChangesAsync();

        return Results.Ok(BenutzerDto.Aus(benutzer));
    }

    private static IResult GroesseUngueltig() =>
        Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["groesse"] = [$"Muss zwischen 1 und {LokAdresseMaximum} liegen."]
        });

    private static IResult KeinFreierBlock(int groesse) =>
        Results.Problem(
            title: $"Es gibt keinen freien Block mit {groesse} Adressen mehr.",
            statusCode: StatusCodes.Status409Conflict);
}
