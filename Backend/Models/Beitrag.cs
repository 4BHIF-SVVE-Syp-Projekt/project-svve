namespace Backend.Models;

public class Beitrag
{
    public int BeitragID { get; set; }
    public int BenutzerID { get; set; }
    public Benutzer? Benutzer { get; set; }
    public short Jahr { get; set; }
    public byte Monat { get; set; }
    public DateOnly? BezahltAm { get; set; }
}
