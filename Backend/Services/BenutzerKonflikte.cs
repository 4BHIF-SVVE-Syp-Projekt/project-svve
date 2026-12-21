using Backend.Data;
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
            var ueberschneidung = await andere
                .Where(b => b.LokAdresseVon != null && b.LokAdresseBis != null
                            && b.LokAdresseVon <= lokBis && lokVon <= b.LokAdresseBis)
                .Select(b => new { b.Benutzername, b.LokAdresseVon, b.LokAdresseBis })
                .FirstOrDefaultAsync();

            if (ueberschneidung is not null)
            {
                return $"LOK-Adressen {lokVon}–{lokBis} überschneiden sich mit {ueberschneidung.Benutzername} " +
                       $"({ueberschneidung.LokAdresseVon}–{ueberschneidung.LokAdresseBis}).";
            }
        }

        return null;
    }

    public static async Task<bool> IstLetzterAdmin(SvveDbContext db, Benutzer benutzer) =>
        benutzer.Rolle == Rolle.Admin &&
        !await db.Benutzer.AnyAsync(b => b.Rolle == Rolle.Admin && b.BenutzerID != benutzer.BenutzerID);
}
