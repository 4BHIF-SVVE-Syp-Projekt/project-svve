using Backend.Models;
using Backend.Services;

namespace Backend.Tests;

public class MonatsstatusRegelnTests
{
    private static readonly DateOnly Beitritt = new(2025, 9, 15);
    private static readonly DateOnly Heute = new(2026, 3, 10);

    [Theory]
    [InlineData(2025, 8)]
    [InlineData(2024, 12)]
    public void VorDemBeitrittsmonat_IstGrau(int jahr, int monat) =>
        Assert.Equal(Monatsstatus.Grau, MonatsstatusService.Bestimme(Beitritt, jahr, monat, null, Heute));

    [Fact]
    public void BeitrittsmonatSelbst_IstNichtGrau_AuchBeiBeitrittMitteDesMonats() =>
        Assert.Equal(Monatsstatus.Rot, MonatsstatusService.Bestimme(Beitritt, 2025, 9, null, Heute));

    [Theory]
    [InlineData(2025, 10)]
    [InlineData(2026, 3)]
    [InlineData(2026, 12)]
    public void Bezahlt_IstGruen_AuchImVoraus(int jahr, int monat) =>
        Assert.Equal(Monatsstatus.Gruen, MonatsstatusService.Bestimme(Beitritt, jahr, monat, new DateOnly(2026, 1, 1), Heute));

    [Theory]
    [InlineData(2025, 11)]
    [InlineData(2026, 2)]
    [InlineData(2026, 3)]
    public void VergangenOderAktuellUnbezahlt_IstRot(int jahr, int monat) =>
        Assert.Equal(Monatsstatus.Rot, MonatsstatusService.Bestimme(Beitritt, jahr, monat, null, Heute));

    [Theory]
    [InlineData(2026, 4)]
    [InlineData(2027, 1)]
    public void ZukunftUnbezahlt_IstWeiss(int jahr, int monat) =>
        Assert.Equal(Monatsstatus.Weiss, MonatsstatusService.Bestimme(Beitritt, jahr, monat, null, Heute));

    [Fact]
    public void Berechne_LiefertZwoelfMonateUndZaehltOffene()
    {
        var benutzer = new Benutzer { BenutzerID = 7, Beitrittsdatum = Beitritt };
        var beitraege = new[]
        {
            new Beitrag { BenutzerID = 7, Jahr = 2025, Monat = 9, BezahltAm = new DateOnly(2025, 9, 20) },
            new Beitrag { BenutzerID = 7, Jahr = 2025, Monat = 10, BezahltAm = null },
            new Beitrag { BenutzerID = 8, Jahr = 2025, Monat = 11, BezahltAm = new DateOnly(2025, 11, 1) }
        };

        var jahr = MonatsstatusService.Berechne(benutzer, 2025, beitraege, Heute);

        Assert.Equal(
            ["grau", "grau", "grau", "grau", "grau", "grau", "grau", "grau", "gruen", "rot", "rot", "rot"],
            jahr.Monate.Select(m => m.Status));
        Assert.Equal(3, jahr.AnzahlOffen);
        Assert.Equal(new DateOnly(2025, 9, 20), jahr.Monate[8].BezahltAm);
    }
}
