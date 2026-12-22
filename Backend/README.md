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
`mitglied` hat die Beiträge für 09–11/2025 bezahlt, alles danach ist offen.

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

Ohne Token → `401`, falsche Rolle → `403`.

## Benutzerverwaltung (nur Admin)

| Methode | Pfad | Antwort |
|---|---|---|
| `GET` | `/api/admin/users` | alle Benutzer |
| `GET` | `/api/admin/users/{id}` | ein Benutzer, sonst `404` |
| `POST` | `/api/admin/users` | `201` + neuer Benutzer |
| `PATCH` | `/api/admin/users/{id}` | `200` + geänderter Benutzer |
| `DELETE` | `/api/admin/users/{id}` | `204` |

**Anlegen** – Pflicht: `benutzername`, `vorname`, `nachname`, `email`, `passwort` (mind. 8 Zeichen).
Optional: `rolle` (`Mitglied`/`Admin`, Standard Mitglied), `sprache` (`de`/`en`/`hu`, Standard de),
`beitrittsdatum` (Standard heute, nicht in der Zukunft), `zuegeOeffentlich`, `lokAdresseVon` + `lokAdresseBis`.

**Ändern** – nur die Felder schicken, die sich ändern sollen. `lokAdressenEntfernen: true` löscht den LOK-Bereich.
`beitrittsdatum` mitschicken → `422`, das Beitrittsdatum ist nach dem Anlegen fix.

**Fehler**
- `400` ungültige Eingaben, mit Feldname (z. B. `"email": ["Keine gültige E-Mail-Adresse."]`)
- `409` Benutzername oder E-Mail schon vergeben (Groß-/Kleinschreibung egal), LOK-Bereich überschneidet sich mit einem anderen Benutzer, eigenes Konto löschen, sich selbst die Admin-Rolle entziehen, letzten Admin entfernen
- `404` Benutzer gibt es nicht

## LOK-Adressen (nur Admin)

Jeder Benutzer kann einen eigenen Bereich an DCC-Adressen (1–9999) haben, Bereiche dürfen sich nicht überschneiden.

**Übersicht** – `GET /api/admin/lok-adressen`
Standard: Blöcke zu 100 Adressen (1–99, 100–199, …, 9900–9999), jeweils mit `frei` und `belegtDurch`.
Optional `start`, `ende`, `schritt`, z. B. `?start=100&ende=1000&schritt=50` (höchstens 1000 Blöcke).

**Vorschlag** – `GET /api/admin/lok-adressen/naechster-freier?groesse=100` → erster komplett freier Block.

**Vergeben** – `POST /api/admin/users/{id}/lok-adressen`
- `{}` → nächster freier 100er-Block
- `{ "groesse": 20 }` → nächster freier Block mit 20 Adressen
- `{ "von": 1234, "bis": 1250 }` → genau dieser Bereich

Ein vorhandener Bereich des Benutzers wird ersetzt. Fehler: `400` ungültige Grenzen, `409` Überschneidung oder kein freier Block mehr, `404` Benutzer gibt es nicht.

## Monatsstatus (Mitgliedsbeiträge)

In der Tabelle `Beitrag` steht pro Benutzer und Monat nur, **wann** bezahlt wurde (`BezahltAm`).
Die Farbe wird daraus berechnet:

| Status | Wann |
|---|---|
| `grau` | Monat liegt vor dem Monat des Beitrittsdatums |
| `gruen` | bezahlt (auch im Voraus) |
| `rot` | nicht bezahlt, vom Beitrittsmonat bis einschließlich aktuellem Monat |
| `weiss` | nicht bezahlt und in der Zukunft |

| Methode | Pfad | Wer |
|---|---|---|
| `GET` | `/api/users/me/monatsstatus?jahr=2025` | angemeldeter Benutzer, eigener Status |
| `GET` | `/api/users/me` | enthält `kalenderstatus` für das aktuelle Jahr |
| `GET` | `/api/admin/monatsstatus?jahr=2025` | Admin, alle Benutzer |
| `GET` | `/api/admin/users/{id}/monatsstatus?jahr=2025` | Admin, ein Benutzer |
| `PATCH` | `/api/admin/users/{id}/monatsstatus/{jahr}/{monat}` | Admin, Zahlung setzen |

Ohne `jahr` wird das aktuelle Jahr genommen. Antwort: `jahr`, `anzahlOffen` (rote Monate) und 12 `monate` mit `status` und `bezahltAm`.

Zahlung setzen: `{ "bezahlt": true }` (Datum = heute) oder `{ "bezahlt": true, "bezahltAm": "2025-12-04" }`,
zurücknehmen mit `{ "bezahlt": false }`. Monat vor dem Beitritt → `422`, ungültiger Monat/Jahr/Datum → `400`.

Wird ein Benutzer gelöscht, werden seine Beiträge mitgelöscht. Beispiel-Requests: `Backend.http` (in VS Code mit der Erweiterung „REST Client“ oder in Rider/Visual Studio direkt ausführbar).

Der Token-Schlüssel für die Entwicklung steht in `appsettings.Development.json` (`Jwt:Key`).
Das Frontend unter `http://localhost:4200` ist per CORS freigegeben.

## Tests

Im Ordner `project-svve`:
```powershell
dotnet test
```
Die Tests laufen mit einer In-Memory-Datenbank, brauchen also keinen SQL Server.
