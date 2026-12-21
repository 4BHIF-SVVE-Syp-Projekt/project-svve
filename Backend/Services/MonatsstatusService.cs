using Backend.Data;
using Backend.Dtos;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class MonatsstatusService(SvveDbContext db, TimeProvider zeit)
{
    public const int FruehestesJahr = 2000;
    public const int SpaetestesJahr = 2100;

    public DateOnly Heute => DateOnly.FromDateTime(zeit.GetLocalNow().DateTime);

    public static bool IstGueltigesJahr(int jahr) => jahr is >= FruehestesJahr and <= SpaetestesJahr;

    public static Monatsstatus Bestimme(DateOnly beitrittsdatum, int jahr, int monat, DateOnly? bezahltAm, DateOnly heute)
    {
        var dieserMonat = new DateOnly(jahr, monat, 1);
        var beitrittsMonat = new DateOnly(beitrittsdatum.Year, beitrittsdatum.Month, 1);
        var aktuellerMonat = new DateOnly(heute.Year, heute.Month, 1);

        if (dieserMonat < beitrittsMonat)
        {
            return Monatsstatus.Grau;
        }

        if (bezahltAm is not null)
        {
            return Monatsstatus.Gruen;
        }

        return dieserMonat > aktuellerMonat ? Monatsstatus.Weiss : Monatsstatus.Rot;
    }

    public static string AlsText(Monatsstatus status) => status switch
    {
        Monatsstatus.Grau => "grau",
        Monatsstatus.Gruen => "gruen",
        Monatsstatus.Rot => "rot",
        Monatsstatus.Weiss => "weiss",
        _ => throw new ArgumentOutOfRangeException(nameof(status))
    };

    public static JahresStatusDto Berechne(Benutzer benutzer, int jahr, IEnumerable<Beitrag> beitraege, DateOnly heute)
    {
        var bezahlt = beitraege
            .Where(b => b.BenutzerID == benutzer.BenutzerID && b.Jahr == jahr)
            .ToDictionary(b => (int)b.Monat, b => b.BezahltAm);

        var monate = Enumerable.Range(1, 12)
            .Select(monat =>
            {
                var bezahltAm = bezahlt.GetValueOrDefault(monat);
                var status = Bestimme(benutzer.Beitrittsdatum, jahr, monat, bezahltAm, heute);
                return new MonatDto(monat, AlsText(status), bezahltAm);
            })
            .ToList();

        return new JahresStatusDto(jahr, monate.Count(m => m.Status == AlsText(Monatsstatus.Rot)), monate);
    }

    public async Task<JahresStatusDto> FuerBenutzer(Benutzer benutzer, int jahr)
    {
        var beitraege = await db.Beitraege.AsNoTracking()
            .Where(b => b.BenutzerID == benutzer.BenutzerID && b.Jahr == jahr)
            .ToListAsync();

        return Berechne(benutzer, jahr, beitraege, Heute);
    }

    public async Task<List<BenutzerJahresStatusDto>> FuerAlle(int jahr)
    {
        var benutzer = await db.Benutzer.AsNoTracking().OrderBy(b => b.Benutzername).ToListAsync();
        var beitraege = await db.Beitraege.AsNoTracking().Where(b => b.Jahr == jahr).ToListAsync();
        var heute = Heute;

        return benutzer
            .Select(b =>
            {
                var status = Berechne(b, jahr, beitraege, heute);
                return new BenutzerJahresStatusDto(b.BenutzerID, b.Benutzername, status.AnzahlOffen, status.Monate);
            })
            .ToList();
    }
}
