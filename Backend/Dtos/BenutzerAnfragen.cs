namespace Backend.Dtos;

public record BenutzerAnlegenAnfrage(
    string Benutzername,
    string Vorname,
    string Nachname,
    string Email,
    string Passwort,
    string? Rolle,
    string? Sprache,
    DateOnly? Beitrittsdatum,
    bool? ZuegeOeffentlich,
    int? LokAdresseVon,
    int? LokAdresseBis);

public record BenutzerAendernAnfrage(
    string? Benutzername,
    string? Vorname,
    string? Nachname,
    string? Email,
    string? Passwort,
    string? Rolle,
    string? Sprache,
    bool? ZuegeOeffentlich,
    int? LokAdresseVon,
    int? LokAdresseBis,
    bool? LokAdressenEntfernen,
    DateOnly? Beitrittsdatum);
