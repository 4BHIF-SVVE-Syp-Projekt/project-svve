using System.Security.Claims;
using Backend.Auth;
using Backend.Data;
using Backend.Dtos;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Backend.Endpoints;

public static class AdminEndpoints
{
    public static RouteGroupBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var gruppe = app.MapGroup("/api/admin").WithTags("Admin").RequireAuthorization(Richtlinien.NurAdmin);

        gruppe.MapGet("/users", AlleBenutzer);
        gruppe.MapGet("/users/{id:int}", EinBenutzer).WithName(nameof(EinBenutzer));
        gruppe.MapPost("/users", BenutzerAnlegen);
        gruppe.MapPatch("/users/{id:int}", BenutzerAendern);
        gruppe.MapDelete("/users/{id:int}", BenutzerLoeschen);

        return gruppe;
    }

    private static async Task<IResult> AlleBenutzer(SvveDbContext db)
    {
        var benutzer = await db.Benutzer.AsNoTracking().OrderBy(b => b.BenutzerID).ToListAsync();
        return Results.Ok(benutzer.Select(BenutzerDto.Aus));
    }

    private static async Task<IResult> EinBenutzer(int id, SvveDbContext db)
    {
        var benutzer = await db.Benutzer.FindAsync(id);
        return benutzer is null ? BenutzerNichtGefunden(id) : Results.Ok(BenutzerDto.Aus(benutzer));
    }

    private static async Task<IResult> BenutzerAnlegen(
        BenutzerAnlegenAnfrage anfrage,
        SvveDbContext db,
        IPasswordHasher<Benutzer> hasher,
        TimeProvider zeit)
    {
        var heute = DateOnly.FromDateTime(zeit.GetLocalNow().DateTime);
        var pruefung = new BenutzerValidierung();
        pruefung.PruefeText("benutzername", anfrage.Benutzername, 50, pflicht: true);
        pruefung.PruefeText("vorname", anfrage.Vorname, 50, pflicht: true);
        pruefung.PruefeText("nachname", anfrage.Nachname, 50, pflicht: true);
        pruefung.PruefeEmail(anfrage.Email, pflicht: true);
        pruefung.PruefePasswort(anfrage.Passwort, pflicht: true);
        var rolle = pruefung.PruefeRolle(anfrage.Rolle);
        var sprache = pruefung.PruefeSprache(anfrage.Sprache);
        pruefung.PruefeLokAdressen(anfrage.LokAdresseVon, anfrage.LokAdresseBis);
        pruefung.PruefeBeitrittsdatum(anfrage.Beitrittsdatum, heute);

        if (pruefung.HatFehler)
        {
            return Results.ValidationProblem(pruefung.Fehler);
        }

        var benutzername = anfrage.Benutzername.Trim();
        var email = anfrage.Email.Trim();

        var konflikt = await BenutzerKonflikte.SucheKonflikt(
            db, null, benutzername, email, anfrage.LokAdresseVon, anfrage.LokAdresseBis);
        if (konflikt is not null)
        {
            return Konflikt(konflikt);
        }

        var benutzer = new Benutzer
        {
            Benutzername = benutzername,
            Vorname = anfrage.Vorname.Trim(),
            Nachname = anfrage.Nachname.Trim(),
            Email = email,
            Rolle = rolle ?? Rolle.Mitglied,
            Sprache = sprache ?? "de",
            Beitrittsdatum = anfrage.Beitrittsdatum ?? heute,
            ZuegeOeffentlich = anfrage.ZuegeOeffentlich ?? false,
            LokAdresseVon = anfrage.LokAdresseVon,
            LokAdresseBis = anfrage.LokAdresseBis
        };
        benutzer.PasswortHash = hasher.HashPassword(benutzer, anfrage.Passwort);

        db.Benutzer.Add(benutzer);
        await db.SaveChangesAsync();

        return Results.CreatedAtRoute(nameof(EinBenutzer), new { id = benutzer.BenutzerID }, BenutzerDto.Aus(benutzer));
    }

    private static async Task<IResult> BenutzerAendern(
        int id,
        BenutzerAendernAnfrage anfrage,
        ClaimsPrincipal angemeldet,
        SvveDbContext db,
        IPasswordHasher<Benutzer> hasher)
    {
        if (anfrage.Beitrittsdatum is not null)
        {
            return Results.Problem(
                title: "Beitrittsdatum kann nach dem Anlegen nicht mehr geändert werden.",
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        var benutzer = await db.Benutzer.FindAsync(id);
        if (benutzer is null)
        {
            return BenutzerNichtGefunden(id);
        }

        var pruefung = new BenutzerValidierung();
        pruefung.PruefeText("benutzername", anfrage.Benutzername, 50, pflicht: false);
        pruefung.PruefeText("vorname", anfrage.Vorname, 50, pflicht: false);
        pruefung.PruefeText("nachname", anfrage.Nachname, 50, pflicht: false);
        pruefung.PruefeEmail(anfrage.Email, pflicht: false);
        pruefung.PruefePasswort(anfrage.Passwort, pflicht: false);
        var rolle = pruefung.PruefeRolle(anfrage.Rolle);
        var sprache = pruefung.PruefeSprache(anfrage.Sprache);
        pruefung.PruefeLokAdressen(anfrage.LokAdresseVon, anfrage.LokAdresseBis);

        if (anfrage.LokAdressenEntfernen == true && (anfrage.LokAdresseVon is not null || anfrage.LokAdresseBis is not null))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["lokAdressen"] = ["Entweder neue LOK-Adressen angeben oder entfernen, nicht beides."]
            });
        }

        if (pruefung.HatFehler)
        {
            return Results.ValidationProblem(pruefung.Fehler);
        }

        var benutzername = anfrage.Benutzername?.Trim();
        var email = anfrage.Email?.Trim();

        var konflikt = await BenutzerKonflikte.SucheKonflikt(
            db, id, benutzername, email, anfrage.LokAdresseVon, anfrage.LokAdresseBis);
        if (konflikt is not null)
        {
            return Konflikt(konflikt);
        }

        if (rolle == Rolle.Mitglied && await BenutzerKonflikte.IstLetzterAdmin(db, benutzer))
        {
            return Konflikt("Der letzte Admin kann nicht zum Mitglied gemacht werden.");
        }

        if (rolle == Rolle.Mitglied && benutzer.BenutzerID == angemeldet.BenutzerId())
        {
            return Konflikt("Du kannst dir die Admin-Rolle nicht selbst entziehen.");
        }

        if (benutzername is not null) benutzer.Benutzername = benutzername;
        if (anfrage.Vorname is not null) benutzer.Vorname = anfrage.Vorname.Trim();
        if (anfrage.Nachname is not null) benutzer.Nachname = anfrage.Nachname.Trim();
        if (email is not null) benutzer.Email = email;
        if (anfrage.Passwort is not null) benutzer.PasswortHash = hasher.HashPassword(benutzer, anfrage.Passwort);
        if (rolle is not null) benutzer.Rolle = rolle.Value;
        if (sprache is not null) benutzer.Sprache = sprache;
        if (anfrage.ZuegeOeffentlich is not null) benutzer.ZuegeOeffentlich = anfrage.ZuegeOeffentlich.Value;

        if (anfrage.LokAdressenEntfernen == true)
        {
            benutzer.LokAdresseVon = null;
            benutzer.LokAdresseBis = null;
        }
        else if (anfrage.LokAdresseVon is not null)
        {
            benutzer.LokAdresseVon = anfrage.LokAdresseVon;
            benutzer.LokAdresseBis = anfrage.LokAdresseBis;
        }

        await db.SaveChangesAsync();
        return Results.Ok(BenutzerDto.Aus(benutzer));
    }

    private static async Task<IResult> BenutzerLoeschen(int id, ClaimsPrincipal angemeldet, SvveDbContext db)
    {
        var benutzer = await db.Benutzer.Include(b => b.Beitraege).SingleOrDefaultAsync(b => b.BenutzerID == id);
        if (benutzer is null)
        {
            return BenutzerNichtGefunden(id);
        }

        if (benutzer.BenutzerID == angemeldet.BenutzerId())
        {
            return Konflikt("Du kannst dein eigenes Konto nicht löschen.");
        }

        if (await BenutzerKonflikte.IstLetzterAdmin(db, benutzer))
        {
            return Konflikt("Der letzte Admin kann nicht gelöscht werden.");
        }

        db.Benutzer.Remove(benutzer);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    private static IResult BenutzerNichtGefunden(int id) =>
        Results.Problem(title: $"Benutzer {id} wurde nicht gefunden.", statusCode: StatusCodes.Status404NotFound);

    private static IResult Konflikt(string meldung) =>
        Results.Problem(title: meldung, statusCode: StatusCodes.Status409Conflict);
}
