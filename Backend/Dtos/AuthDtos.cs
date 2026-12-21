namespace Backend.Dtos;

public record LoginAnfrage(string Benutzername, string Passwort);

public record LoginAntwort(string Token, DateTimeOffset LaeuftAbUm, BenutzerDto Benutzer);
