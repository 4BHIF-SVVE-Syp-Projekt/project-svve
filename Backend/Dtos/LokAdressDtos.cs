namespace Backend.Dtos;

public record LokBelegung(int BenutzerID, string Benutzername, int Von, int Bis);

public record LokBlock(int Von, int Bis, bool Frei, IReadOnlyList<LokBelegung> BelegtDurch);

public record LokUebersicht(int Start, int Ende, int Schritt, int AnzahlFrei, IReadOnlyList<LokBlock> Bloecke);

public record LokVergabeAnfrage(int? Von, int? Bis, int? Groesse);
