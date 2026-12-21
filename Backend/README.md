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

## Login und Berechtigungen

| Endpunkt | Wer darf |
|---|---|
| `POST /api/auth/login` | alle – liefert ein JWT-Token |
| `GET /api/users/me` | jeder angemeldete Benutzer, nur die **eigenen** Daten |
| `/api/admin/...` | nur Rolle `Admin` (sonst 403) |

Login mit Benutzername **oder** E-Mail:
```json
POST /api/auth/login
{ "benutzername": "admin", "passwort": "admin" }
```
Das `token` aus der Antwort bei allen weiteren Anfragen mitschicken:
`Authorization: Bearer <token>`. Im Token stehen `sub` (BenutzerID), `name` und `role`.

Ohne Token → `401`, falsche Rolle → `403`. Beispiel-Requests: `Backend.http` (in VS Code mit der Erweiterung „REST Client“ oder in Rider/Visual Studio direkt ausführbar).

Der Token-Schlüssel für die Entwicklung steht in `appsettings.Development.json` (`Jwt:Key`).
Das Frontend unter `http://localhost:4200` ist per CORS freigegeben.

## Tests

Im Ordner `project-svve`:
```powershell
dotnet test
```
Die Tests laufen mit einer In-Memory-Datenbank, brauchen also keinen SQL Server.
