namespace Backend.Models;

public class Benutzer
{
    public int BenutzerID { get; set; }
    public string Benutzername { get; set; } = "";
    public string Vorname { get; set; } = "";
    public string Nachname { get; set; } = "";
    public string Email { get; set; } = "";
    public string? PasswortHash { get; set; }
    public string? GoogleID { get; set; }
    public Rolle Rolle { get; set; } = Rolle.Mitglied;
    public DateOnly Beitrittsdatum { get; set; }
    public string Sprache { get; set; } = "de";
    public bool ZuegeOeffentlich { get; set; }
    public int? LokAdresseVon { get; set; }
    public int? LokAdresseBis { get; set; }
    public List<Beitrag> Beitraege { get; set; } = [];
}
