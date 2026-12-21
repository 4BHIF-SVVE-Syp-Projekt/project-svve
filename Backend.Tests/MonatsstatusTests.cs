using System.Net;
using System.Net.Http.Json;
using Backend.Data;
using Backend.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Backend.Tests;

public class MonatsstatusTests
{
    private record MeineDatenMitKalender(string Benutzername, JahresStatusDto Kalenderstatus);

    private static readonly string[] Mitglied2025 =
        ["grau", "grau", "grau", "grau", "grau", "grau", "grau", "grau", "gruen", "gruen", "gruen", "rot"];

    private static DateOnly Heute => DateOnly.FromDateTime(DateTime.Now);

    [Fact]
    public async Task Mitglied_SiehtEigenenStatus()
    {
        using var factory = new SvveApiFactory();
        var mitglied = await factory.CreateClient().AngemeldetAlsAsync("mitglied", "mitglied");

        var jahr = await mitglied.GetFromJsonAsync<JahresStatusDto>("/api/users/me/monatsstatus?jahr=2025");

        Assert.Equal(Mitglied2025, jahr!.Monate.Select(m => m.Status));
        Assert.Equal(1, jahr.AnzahlOffen);
        Assert.Equal(new DateOnly(2025, 9, 3), jahr.Monate[8].BezahltAm);
    }

    [Fact]
    public async Task ZukuenftigesJahr_IstWeiss()
    {
        using var factory = new SvveApiFactory();
        var mitglied = await factory.CreateClient().AngemeldetAlsAsync("mitglied", "mitglied");

        var jahr = await mitglied.GetFromJsonAsync<JahresStatusDto>($"/api/users/me/monatsstatus?jahr={Heute.Year + 1}");

        Assert.All(jahr!.Monate, m => Assert.Equal("weiss", m.Status));
    }

    [Fact]
    public async Task Me_EnthaeltKalenderstatusDesAktuellenJahres()
    {
        using var factory = new SvveApiFactory();
        var mitglied = await factory.CreateClient().AngemeldetAlsAsync("mitglied", "mitglied");

        var ich = await mitglied.GetFromJsonAsync<MeineDatenMitKalender>("/api/users/me");

        Assert.Equal("mitglied", ich!.Benutzername);
        Assert.Equal(Heute.Year, ich.Kalenderstatus.Jahr);
        Assert.Equal(12, ich.Kalenderstatus.Monate.Count);
    }

    [Fact]
    public async Task Admin_SiehtUebersichtAllerBenutzer()
    {
        using var factory = new SvveApiFactory();
        var admin = await factory.CreateClient().AngemeldetAlsAsync("admin", "admin");

        var alle = await admin.GetFromJsonAsync<List<BenutzerJahresStatusDto>>("/api/admin/monatsstatus?jahr=2025");

        Assert.Equal(["admin", "mitglied"], alle!.Select(b => b.Benutzername));
        Assert.Equal(Mitglied2025, alle[1].Monate.Select(m => m.Status));
    }

    [Fact]
    public async Task Admin_SetztZahlungUndNimmtSieZurueck()
    {
        using var factory = new SvveApiFactory();
        var admin = await factory.CreateClient().AngemeldetAlsAsync("admin", "admin");

        var bezahlt = await admin.PatchAsJsonAsync("/api/admin/users/2/monatsstatus/2025/12", new { bezahlt = true });
        var nachZahlung = await bezahlt.Content.ReadFromJsonAsync<JahresStatusDto>();

        Assert.Equal(HttpStatusCode.OK, bezahlt.StatusCode);
        Assert.Equal("gruen", nachZahlung!.Monate[11].Status);
        Assert.Equal(Heute, nachZahlung.Monate[11].BezahltAm);
        Assert.Equal(0, nachZahlung.AnzahlOffen);

        var zurueck = await admin.PatchAsJsonAsync("/api/admin/users/2/monatsstatus/2025/12", new { bezahlt = false });
        var nachStorno = await zurueck.Content.ReadFromJsonAsync<JahresStatusDto>();

        Assert.Equal("rot", nachStorno!.Monate[11].Status);
        Assert.Null(nachStorno.Monate[11].BezahltAm);
    }

    [Fact]
    public async Task Admin_SetztZahlungMitDatum()
    {
        using var factory = new SvveApiFactory();
        var admin = await factory.CreateClient().AngemeldetAlsAsync("admin", "admin");

        var antwort = await admin.PatchAsJsonAsync("/api/admin/users/2/monatsstatus/2025/12", new { bezahlt = true, bezahltAm = "2025-12-04" });

        var jahr = await antwort.Content.ReadFromJsonAsync<JahresStatusDto>();
        Assert.Equal(new DateOnly(2025, 12, 4), jahr!.Monate[11].BezahltAm);
    }

    [Fact]
    public async Task Admin_ZahlungVorBeitritt_Liefert422()
    {
        using var factory = new SvveApiFactory();
        var admin = await factory.CreateClient().AngemeldetAlsAsync("admin", "admin");

        var antwort = await admin.PatchAsJsonAsync("/api/admin/users/2/monatsstatus/2025/8", new { bezahlt = true });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, antwort.StatusCode);
    }

    public static TheoryData<string, object, string> UngueltigeZahlungen => new()
    {
        { "/api/admin/users/2/monatsstatus/2025/13", new { bezahlt = true }, "monat" },
        { "/api/admin/users/2/monatsstatus/1999/5", new { bezahlt = true }, "jahr" },
        { "/api/admin/users/2/monatsstatus/2025/12", new { bezahlt = true, bezahltAm = "2099-01-01" }, "bezahltAm" },
        { "/api/admin/users/2/monatsstatus/2025/12", new { bezahlt = false, bezahltAm = "2025-12-01" }, "bezahltAm" }
    };

    [Theory]
    [MemberData(nameof(UngueltigeZahlungen))]
    public async Task Admin_UngueltigeZahlung_Liefert400(string pfad, object anfrage, string feld)
    {
        using var factory = new SvveApiFactory();
        var admin = await factory.CreateClient().AngemeldetAlsAsync("admin", "admin");

        var antwort = await admin.PatchAsJsonAsync(pfad, anfrage);

        Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
        Assert.Contains($"\"{feld}\"", await antwort.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Admin_UnbekannterBenutzer_Liefert404()
    {
        using var factory = new SvveApiFactory();
        var admin = await factory.CreateClient().AngemeldetAlsAsync("admin", "admin");

        var lesen = await admin.GetAsync("/api/admin/users/99999/monatsstatus");
        var setzen = await admin.PatchAsJsonAsync("/api/admin/users/99999/monatsstatus/2025/12", new { bezahlt = true });

        Assert.Equal(HttpStatusCode.NotFound, lesen.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, setzen.StatusCode);
    }

    [Fact]
    public async Task Mitglied_DarfFremdenStatusNichtSehenUndNichtsSetzen()
    {
        using var factory = new SvveApiFactory();
        var mitglied = await factory.CreateClient().AngemeldetAlsAsync("mitglied", "mitglied");

        var fremd = await mitglied.GetAsync("/api/admin/users/1/monatsstatus");
        var alle = await mitglied.GetAsync("/api/admin/monatsstatus");
        var setzen = await mitglied.PatchAsJsonAsync("/api/admin/users/2/monatsstatus/2025/12", new { bezahlt = true });

        Assert.All([fremd, alle, setzen], a => Assert.Equal(HttpStatusCode.Forbidden, a.StatusCode));
    }

    [Fact]
    public async Task BenutzerLoeschen_LoeschtAuchSeineBeitraege()
    {
        using var factory = new SvveApiFactory();
        var admin = await factory.CreateClient().AngemeldetAlsAsync("admin", "admin");
        var neu = await (await admin.PostAsJsonAsync("/api/admin/users", new
        {
            benutzername = "zahler",
            vorname = "Z",
            nachname = "Z",
            email = "zahler@test.at",
            passwort = "sicheresPasswort",
            beitrittsdatum = "2025-01-01"
        })).Content.ReadFromJsonAsync<BenutzerDto>();
        await admin.PatchAsJsonAsync($"/api/admin/users/{neu!.BenutzerID}/monatsstatus/2025/3", new { bezahlt = true });

        await admin.DeleteAsync($"/api/admin/users/{neu.BenutzerID}");

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SvveDbContext>();
        Assert.False(await db.Beitraege.AnyAsync(b => b.BenutzerID == neu.BenutzerID));
    }
}
