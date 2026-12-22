using Backend.Data;
using Backend.Dtos;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using static Backend.Data.Configurations.BenutzerConfiguration;

namespace Backend.Services;

public class LokAdressService(SvveDbContext db)
{
    public const int StandardSchritt = 100;
    public const int MaximaleAnzahlBloecke = 1000;

    public static Dictionary<string, string[]> PruefeUebersicht(int start, int ende, int schritt)
    {
        var fehler = new Dictionary<string, string[]>();

        if (start < LokAdresseMinimum || start > LokAdresseMaximum)
        {
            fehler["start"] = [$"Muss zwischen {LokAdresseMinimum} und {LokAdresseMaximum} liegen."];
        }

        if (ende < LokAdresseMinimum || ende > LokAdresseMaximum)
        {
            fehler["ende"] = [$"Muss zwischen {LokAdresseMinimum} und {LokAdresseMaximum} liegen."];
        }

        if (start > ende)
        {
            fehler["ende"] = ["Ende muss größer oder gleich Start sein."];
        }

        if (schritt < 1 || schritt > LokAdresseMaximum)
        {
            fehler["schritt"] = [$"Muss zwischen 1 und {LokAdresseMaximum} liegen."];
        }
        else if (fehler.Count == 0 && Bloecke(start, ende, schritt).Count() > MaximaleAnzahlBloecke)
        {
            fehler["schritt"] = [$"Ergibt mehr als {MaximaleAnzahlBloecke} Blöcke – Schritt vergrößern oder Bereich verkleinern."];
        }

        return fehler;
    }

    public static IEnumerable<(int Von, int Bis)> Bloecke(int start, int ende, int schritt)
    {
        for (var blockAnfang = start / schritt * schritt; blockAnfang <= ende; blockAnfang += schritt)
        {
            yield return (Math.Max(blockAnfang, start), Math.Min(blockAnfang + schritt - 1, ende));
        }
    }

    public async Task<LokUebersicht> Uebersicht(int start, int ende, int schritt)
    {
        var belegungen = await Belegungen(start, ende);

        var bloecke = Bloecke(start, ende, schritt)
            .Select(block =>
            {
                var belegt = belegungen.Where(b => b.Von <= block.Bis && block.Von <= b.Bis).ToList();
                return new LokBlock(block.Von, block.Bis, belegt.Count == 0, belegt);
            })
            .ToList();

        return new LokUebersicht(start, ende, schritt, bloecke.Count(b => b.Frei), bloecke);
    }

    public async Task<LokBelegung?> SucheUeberschneidung(int von, int bis, int? ausserBenutzerId)
    {
        var belegungen = await Belegungen(von, bis);
        return belegungen.FirstOrDefault(b => b.BenutzerID != ausserBenutzerId);
    }

    public async Task<(int Von, int Bis)?> NaechsterFreierBlock(int groesse, int? ausserBenutzerId)
    {
        var belegungen = (await Belegungen(LokAdresseMinimum, LokAdresseMaximum))
            .Where(b => b.BenutzerID != ausserBenutzerId)
            .ToList();

        foreach (var block in Bloecke(LokAdresseMinimum, LokAdresseMaximum, groesse))
        {
            if (block.Bis - block.Von + 1 < groesse && block.Von != LokAdresseMinimum)
            {
                continue;
            }

            if (!belegungen.Any(b => b.Von <= block.Bis && block.Von <= b.Bis))
            {
                return block;
            }
        }

        return null;
    }

    private Task<List<LokBelegung>> Belegungen(int von, int bis) =>
        db.Benutzer.AsNoTracking()
            .Where(b => b.LokAdresseVon != null && b.LokAdresseBis != null
                        && b.LokAdresseVon <= bis && von <= b.LokAdresseBis)
            .OrderBy(b => b.LokAdresseVon)
            .Select(b => new LokBelegung(b.BenutzerID, b.Benutzername, b.LokAdresseVon!.Value, b.LokAdresseBis!.Value))
            .ToListAsync();
}
