using System.ComponentModel.DataAnnotations;
using Backend.Data.Configurations;
using Backend.Models;

namespace Backend.Services;

public class BenutzerValidierung
{
    public const int MindestlaengePasswort = 8;
    public static readonly string[] Sprachen = ["de", "en", "hu"];

    private readonly Dictionary<string, List<string>> fehler = new();

    public bool HatFehler => fehler.Count > 0;

    public Dictionary<string, string[]> Fehler => fehler.ToDictionary(f => f.Key, f => f.Value.ToArray());

    public void Fehlt(string feld) => Melde(feld, "Pflichtfeld.");

    public void PruefeText(string feld, string? wert, int maximaleLaenge, bool pflicht)
    {
        if (string.IsNullOrWhiteSpace(wert))
        {
            if (pflicht || wert is not null)
            {
                Fehlt(feld);
            }
            return;
        }

        if (wert.Trim().Length > maximaleLaenge)
        {
            Melde(feld, $"Höchstens {maximaleLaenge} Zeichen.");
        }
    }

    public void PruefeEmail(string? email, bool pflicht)
    {
        PruefeText("email", email, 255, pflicht);
        if (!string.IsNullOrWhiteSpace(email) && !new EmailAddressAttribute().IsValid(email.Trim()))
        {
            Melde("email", "Keine gültige E-Mail-Adresse.");
        }
    }

    public void PruefePasswort(string? passwort, bool pflicht)
    {
        if (passwort is null)
        {
            if (pflicht)
            {
                Fehlt("passwort");
            }
            return;
        }

        if (passwort.Length < MindestlaengePasswort)
        {
            Melde("passwort", $"Mindestens {MindestlaengePasswort} Zeichen.");
        }
    }

    public Rolle? PruefeRolle(string? rolle)
    {
        if (rolle is null)
        {
            return null;
        }

        if (Enum.TryParse<Rolle>(rolle, ignoreCase: true, out var ergebnis) && Enum.IsDefined(ergebnis))
        {
            return ergebnis;
        }

        Melde("rolle", "Erlaubt: Mitglied, Admin.");
        return null;
    }

    public string? PruefeSprache(string? sprache)
    {
        if (sprache is null)
        {
            return null;
        }

        var klein = sprache.Trim().ToLowerInvariant();
        if (Sprachen.Contains(klein))
        {
            return klein;
        }

        Melde("sprache", "Erlaubt: de, en, hu.");
        return null;
    }

    public void PruefeLokAdressen(int? von, int? bis)
    {
        if (von is null && bis is null)
        {
            return;
        }

        if (von is null || bis is null)
        {
            Melde("lokAdressen", "LokAdresseVon und LokAdresseBis nur gemeinsam angeben.");
            return;
        }

        if (von < BenutzerConfiguration.LokAdresseMinimum || bis > BenutzerConfiguration.LokAdresseMaximum)
        {
            Melde("lokAdressen",
                $"Erlaubt sind Adressen von {BenutzerConfiguration.LokAdresseMinimum} bis {BenutzerConfiguration.LokAdresseMaximum}.");
        }

        if (von > bis)
        {
            Melde("lokAdressen", "LokAdresseVon muss kleiner oder gleich LokAdresseBis sein.");
        }
    }

    public void PruefeBeitrittsdatum(DateOnly? beitrittsdatum, DateOnly heute)
    {
        if (beitrittsdatum > heute)
        {
            Melde("beitrittsdatum", "Darf nicht in der Zukunft liegen.");
        }
    }

    private void Melde(string feld, string meldung)
    {
        if (!fehler.TryGetValue(feld, out var liste))
        {
            fehler[feld] = liste = [];
        }
        liste.Add(meldung);
    }
}
