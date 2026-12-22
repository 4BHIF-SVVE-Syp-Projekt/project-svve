using Backend.Models;

namespace Backend.Dtos;

public record BenutzerDto(
    int BenutzerID,
    string Benutzername,
    string Vorname,
    string Nachname,
    string Email,
    string Rolle,
    DateOnly Beitrittsdatum,
    string Sprache,
    bool ZuegeOeffentlich,
    int? LokAdresseVon,
    int? LokAdresseBis)
{
    public static BenutzerDto Aus(Benutzer benutzer) => new(
        benutzer.BenutzerID,
        benutzer.Benutzername,
        benutzer.Vorname,
        benutzer.Nachname,
        benutzer.Email,
        benutzer.Rolle.ToString(),
        benutzer.Beitrittsdatum,
        benutzer.Sprache,
        benutzer.ZuegeOeffentlich,
        benutzer.LokAdresseVon,
        benutzer.LokAdresseBis);
}
