# SVVE Backend

ASP.NET Core Web API (.NET 10) mit Entity Framework Core und SQL Server.
Die Datenbank wird **im Code** definiert (Code First) und per Migrations bei allen gleich aufgebaut.
SSMS ist nur zum Anschauen und Testen da – Tabellen/Spalten **nicht** in SSMS ändern.

## Einmalig einrichten

1. Eigenen SQL Server starten (lokal installiert oder Docker-Container).
2. `Backend/.env.example` kopieren als `Backend/.env` und den passenden Connection String einkommentieren.
   Die `.env` wird nicht gepusht – jeder hat seine eigene.
3. Im Ordner `Backend`:
   ```powershell
   dotnet tool restore
   dotnet run
   ```
   Beim Start im Development-Modus werden alle Migrations automatisch eingespielt.
   Test: http://localhost:5110/api/health → `{"datenbankErreichbar":true,"anzahlBenutzer":2}`
4. In SSMS mit demselben Server verbinden → Datenbank `SVVE`.

## Nach `git pull`

Einfach `dotnet run` – neue Migrations werden beim Start eingespielt.
Ohne Starten geht es auch mit `dotnet ef database update`.

## Datenbank ändern

1. `git pull`
2. Klasse in `Models/` bzw. Konfiguration in `Data/Configurations/` ändern, Testdaten in `Data/SeedDaten.cs`
3. `dotnet ef migrations add <KurzerName>`
4. `dotnet run` (oder `dotnet ef database update`) und in SSMS kontrollieren
5. Commit + Push inklusive `Migrations/`

Immer nur einer gleichzeitig legt eine Migration an – vorher kurz in der Gruppe Bescheid sagen.

Lokale DB kaputt? `dotnet ef database drop` und danach `dotnet run`.

## Testbenutzer (Seed-Daten)

| Benutzername | Passwort   | Rolle    | LOK-Adressen |
|--------------|------------|----------|--------------|
| admin        | `admin`    | Admin    | 1–99         |
| mitglied     | `mitglied` | Mitglied | 100–199      |

Passwörter werden nur als Hash gespeichert (ASP.NET Core `PasswordHasher`).
