using Backend.Data;
using Backend.Dtos;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public static class BenutzerKonflikte
{
    public static async Task<string?> SucheKonflikt(
        SvveDbContext db,
        int? eigeneId,
        string? benutzername,
        string? email,
        int? lokVon,
        int? lokBis)
    {
        var andere = db.Benutzer.Where(b => b.BenutzerID != eigeneId);

        if (benutzername is not null)
        {
            var name = benutzername.ToLower();
            if (await andere.AnyAsync(b => b.Benutzername.ToLower() == name))
            {
                return $"Benutzername '{benutzername}' ist bereits vergeben.";
            }
        }

        if (email is not null)
        {
            var mail = email.ToLower();
            if (await andere.AnyAsync(b => b.Email.ToLower() == mail))
            {
                return $"E-Mail '{email}' ist bereits vergeben.";
            }
        }

        if (lokVon is not null && lokBis is not null)
        {
            var ueberschneidung = await new LokAdressService(db).SucheUeberschneidung(lokVon.Value, lokBis.Value, eigeneId);
            if (ueberschneidung is not null)
            {
                return UeberschneidungsMeldung(lokVon.Value, lokBis.Value, ueberschneidung);
            }
        }

        return null;
    }

    public static string UeberschneidungsMeldung(int von, int bis, LokBelegung belegung) =>
        $"LOK-Adressen {von}–{bis} überschneiden sich mit {belegung.Benutzername} ({belegung.Von}–{belegung.Bis}).";

    public static async Task<bool> IstLetzterAdmin(SvveDbContext db, Benutzer benutzer) =>
        benutzer.Rolle == Rolle.Admin &&
        !await db.Benutzer.AnyAsync(b => b.Rolle == Rolle.Admin && b.BenutzerID != benutzer.BenutzerID);
}
