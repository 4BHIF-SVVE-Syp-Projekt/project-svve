using System.Security.Claims;
using Backend.Auth;
using Backend.Data;
using Backend.Dtos;
using Backend.Services;
using Microsoft.EntityFrameworkCore;

namespace Backend.Endpoints;

public static class MonatsstatusEndpoints
{
    public static void MapMonatsstatusEndpoints(this IEndpointRouteBuilder app)
    {
        var eigene = app.MapGroup("/api/users/me").WithTags("Monatsstatus").RequireAuthorization();
        eigene.MapGet("/monatsstatus", EigenerStatus);

        var admin = app.MapGroup("/api/admin").WithTags("Monatsstatus").RequireAuthorization(Richtlinien.NurAdmin);
        admin.MapGet("/monatsstatus", AlleStatus);
        admin.MapGet("/users/{id:int}/monatsstatus", StatusEinesBenutzers);
        admin.MapPatch("/users/{id:int}/monatsstatus/{jahr:int}/{monat:int}", ZahlungSetzen);
    }

    private static async Task<IResult> EigenerStatus(
        ClaimsPrincipal angemeldet, SvveDbContext db, MonatsstatusService status, int? jahr)
    {
        var gewaehltesJahr = jahr ?? status.Heute.Year;
        if (!MonatsstatusService.IstGueltigesJahr(gewaehltesJahr))
        {
            return JahrUngueltig();
        }

        var benutzer = await db.Benutzer.FindAsync(angemeldet.BenutzerId());
        return benutzer is null ? Results.Unauthorized() : Results.Ok(await status.FuerBenutzer(benutzer, gewaehltesJahr));
    }

    private static async Task<IResult> AlleStatus(MonatsstatusService status, int? jahr)
    {
        var gewaehltesJahr = jahr ?? status.Heute.Year;
        if (!MonatsstatusService.IstGueltigesJahr(gewaehltesJahr))
        {
            return JahrUngueltig();
        }

        return Results.Ok(await status.FuerAlle(gewaehltesJahr));
    }

    private static async Task<IResult> StatusEinesBenutzers(int id, SvveDbContext db, MonatsstatusService status, int? jahr)
    {
        var gewaehltesJahr = jahr ?? status.Heute.Year;
        if (!MonatsstatusService.IstGueltigesJahr(gewaehltesJahr))
        {
            return JahrUngueltig();
        }

        var benutzer = await db.Benutzer.FindAsync(id);
        return benutzer is null ? BenutzerNichtGefunden(id) : Results.Ok(await status.FuerBenutzer(benutzer, gewaehltesJahr));
    }

    private static async Task<IResult> ZahlungSetzen(
        int id, int jahr, int monat, ZahlungAnfrage anfrage, SvveDbContext db, MonatsstatusService status)
    {
        var fehler = new Dictionary<string, string[]>();
        if (!MonatsstatusService.IstGueltigesJahr(jahr))
        {
            fehler["jahr"] = [$"Muss zwischen {MonatsstatusService.FruehestesJahr} und {MonatsstatusService.SpaetestesJahr} liegen."];
        }
        if (monat is < 1 or > 12)
        {
            fehler["monat"] = ["Muss zwischen 1 und 12 liegen."];
        }
        if (!anfrage.Bezahlt && anfrage.BezahltAm is not null)
        {
            fehler["bezahltAm"] = ["Nur angeben, wenn bezahlt = true."];
        }
        if (anfrage.BezahltAm > status.Heute)
        {
            fehler["bezahltAm"] = ["Darf nicht in der Zukunft liegen."];
        }
        if (fehler.Count > 0)
        {
            return Results.ValidationProblem(fehler);
        }

        var benutzer = await db.Benutzer.FindAsync(id);
        if (benutzer is null)
        {
            return BenutzerNichtGefunden(id);
        }

        if (new DateOnly(jahr, monat, 1) < new DateOnly(benutzer.Beitrittsdatum.Year, benutzer.Beitrittsdatum.Month, 1))
        {
            return Results.Problem(
                title: $"{monat:00}/{jahr} liegt vor dem Beitritt von {benutzer.Benutzername} ({benutzer.Beitrittsdatum:dd.MM.yyyy}).",
                statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        var beitrag = await db.Beitraege.SingleOrDefaultAsync(b => b.BenutzerID == id && b.Jahr == jahr && b.Monat == monat);
        if (beitrag is null)
        {
            beitrag = new Models.Beitrag { BenutzerID = id, Jahr = (short)jahr, Monat = (byte)monat };
            db.Beitraege.Add(beitrag);
        }

        beitrag.BezahltAm = anfrage.Bezahlt ? anfrage.BezahltAm ?? status.Heute : null;
        await db.SaveChangesAsync();

        return Results.Ok(await status.FuerBenutzer(benutzer, jahr));
    }

    private static IResult JahrUngueltig() =>
        Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["jahr"] = [$"Muss zwischen {MonatsstatusService.FruehestesJahr} und {MonatsstatusService.SpaetestesJahr} liegen."]
        });

    private static IResult BenutzerNichtGefunden(int id) =>
        Results.Problem(title: $"Benutzer {id} wurde nicht gefunden.", statusCode: StatusCodes.Status404NotFound);
}
