namespace Backend.Dtos;

public record MonatDto(int Monat, string Status, DateOnly? BezahltAm);

public record JahresStatusDto(int Jahr, int AnzahlOffen, IReadOnlyList<MonatDto> Monate);

public record BenutzerJahresStatusDto(int BenutzerID, string Benutzername, int AnzahlOffen, IReadOnlyList<MonatDto> Monate);

public record ZahlungAnfrage(bool Bezahlt, DateOnly? BezahltAm);

public record MeineDatenDto : BenutzerDto
{
    public MeineDatenDto(BenutzerDto benutzer, JahresStatusDto kalenderstatus) : base(benutzer)
    {
        Kalenderstatus = kalenderstatus;
    }

    public JahresStatusDto Kalenderstatus { get; }
}
