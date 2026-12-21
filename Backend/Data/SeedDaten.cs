using Backend.Models;

namespace Backend.Data;

public static class SeedDaten
{
    public static readonly Benutzer[] Benutzer =
    [
        new()
        {
            BenutzerID = 1,
            Benutzername = "admin",
            Vorname = "Admin",
            Nachname = "SVVE",
            Email = "admin@svve.local",
            PasswortHash = "AQAAAAIAAYagAAAAEDBZcXoPpR1i6GxZBSNd4Yreubr/0qmSt+0Fmf8pZyJPjcMinMPoX/onHliAbqu5Dw==",
            Rolle = Rolle.Admin,
            Beitrittsdatum = new DateOnly(2004, 1, 1),
            Sprache = "hu",
            LokAdresseVon = 1,
            LokAdresseBis = 99
        },
        new()
        {
            BenutzerID = 2,
            Benutzername = "mitglied",
            Vorname = "Test",
            Nachname = "Mitglied",
            Email = "mitglied@svve.local",
            PasswortHash = "AQAAAAIAAYagAAAAEIkqfk5/1vBAx5I84N4kJ9y6k1jESFCBqtBDAu5XVzHCsEF3XFE/7GdhOBlcBsJUWw==",
            Rolle = Rolle.Mitglied,
            Beitrittsdatum = new DateOnly(2025, 9, 1),
            Sprache = "de",
            LokAdresseVon = 100,
            LokAdresseBis = 199
        }
    ];

    public static readonly Beitrag[] Beitraege =
    [
        new() { BeitragID = 1, BenutzerID = 2, Jahr = 2025, Monat = 9, BezahltAm = new DateOnly(2025, 9, 3) },
        new() { BeitragID = 2, BenutzerID = 2, Jahr = 2025, Monat = 10, BezahltAm = new DateOnly(2025, 10, 2) },
        new() { BeitragID = 3, BenutzerID = 2, Jahr = 2025, Monat = 11, BezahltAm = new DateOnly(2025, 11, 5) }
    ];
}
