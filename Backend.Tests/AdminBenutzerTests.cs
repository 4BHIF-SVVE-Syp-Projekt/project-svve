using System.Net;
using System.Net.Http.Json;
using Backend.Dtos;

namespace Backend.Tests;

public class AdminBenutzerTests(SvveApiFactory factory) : IClassFixture<SvveApiFactory>
{
    private static BenutzerAnlegenAnfrage NeuerBenutzer(string name, int? lokVon = null, int? lokBis = null) => new(
        Benutzername: name,
        Vorname: "Vor",
        Nachname: "Nach",
        Email: $"{name}@test.at",
        Passwort: "sicheresPasswort",
        Rolle: null,
        Sprache: null,
        Beitrittsdatum: null,
        ZuegeOeffentlich: null,
        LokAdresseVon: lokVon,
        LokAdresseBis: lokBis);

    private Task<HttpClient> AlsAdmin() => factory.CreateClient().AngemeldetAlsAsync("admin", "admin");

    private static async Task<BenutzerDto> Anlegen(HttpClient admin, BenutzerAnlegenAnfrage anfrage)
    {
        var antwort = await admin.PostAsJsonAsync("/api/admin/users", anfrage);
        Assert.Equal(HttpStatusCode.Created, antwort.StatusCode);
        return (await antwort.Content.ReadFromJsonAsync<BenutzerDto>())!;
    }

    [Fact]
    public async Task Anlegen_SetztStandardwerteUndBeitrittsdatumHeute()
    {
        var admin = await AlsAdmin();

        var antwort = await admin.PostAsJsonAsync("/api/admin/users", NeuerBenutzer("anna", 300, 399));

        Assert.Equal(HttpStatusCode.Created, antwort.StatusCode);
        var neu = await antwort.Content.ReadFromJsonAsync<BenutzerDto>();
        Assert.Equal($"/api/admin/users/{neu!.BenutzerID}", antwort.Headers.Location!.AbsolutePath);
        Assert.Equal("Mitglied", neu.Rolle);
        Assert.Equal("de", neu.Sprache);
        Assert.Equal(DateOnly.FromDateTime(DateTime.Now), neu.Beitrittsdatum);
        Assert.Equal((300, 399), (neu.LokAdresseVon, neu.LokAdresseBis));
    }

    [Fact]
    public async Task Anlegen_NeuerBenutzerKannSichEinloggen()
    {
        var admin = await AlsAdmin();
        await Anlegen(admin, NeuerBenutzer("bernd"));

        var antwort = await factory.CreateClient().LoginAsync("bernd", "sicheresPasswort");

        Assert.Equal(HttpStatusCode.OK, antwort.StatusCode);
    }

    [Theory]
    [InlineData("ADMIN", "x1@test.at")]
    [InlineData("neuername1", "Admin@SVVE.local")]
    public async Task Anlegen_MitVergebenemNamenOderEmail_Liefert409(string name, string email)
    {
        var admin = await AlsAdmin();

        var antwort = await admin.PostAsJsonAsync("/api/admin/users", NeuerBenutzer(name) with { Email = email });

        Assert.Equal(HttpStatusCode.Conflict, antwort.StatusCode);
    }

    [Fact]
    public async Task Anlegen_MitUeberschneidendenLokAdressen_Liefert409()
    {
        var admin = await AlsAdmin();

        var antwort = await admin.PostAsJsonAsync("/api/admin/users", NeuerBenutzer("carla", 150, 250));

        Assert.Equal(HttpStatusCode.Conflict, antwort.StatusCode);
        Assert.Contains("mitglied", await antwort.Content.ReadAsStringAsync());
    }

    public static TheoryData<BenutzerAnlegenAnfrage, string> UngueltigeAnfragen => new()
    {
        { NeuerBenutzer("") , "benutzername" },
        { NeuerBenutzer("dora") with { Email = "keine-mail" }, "email" },
        { NeuerBenutzer("dora") with { Passwort = "kurz" }, "passwort" },
        { NeuerBenutzer("dora") with { Rolle = "Chef" }, "rolle" },
        { NeuerBenutzer("dora") with { Sprache = "fr" }, "sprache" },
        { NeuerBenutzer("dora", 500, null), "lokAdressen" },
        { NeuerBenutzer("dora", 600, 500), "lokAdressen" },
        { NeuerBenutzer("dora", 0, 50), "lokAdressen" },
        { NeuerBenutzer("dora") with { Beitrittsdatum = DateOnly.FromDateTime(DateTime.Now).AddDays(1) }, "beitrittsdatum" }
    };

    [Theory]
    [MemberData(nameof(UngueltigeAnfragen))]
    public async Task Anlegen_MitUngueltigenDaten_Liefert400MitFeld(BenutzerAnlegenAnfrage anfrage, string feld)
    {
        var admin = await AlsAdmin();

        var antwort = await admin.PostAsJsonAsync("/api/admin/users", anfrage);

        Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
        Assert.Contains($"\"{feld}\"", await antwort.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task EinBenutzer_LiefertBenutzerOder404()
    {
        var admin = await AlsAdmin();

        var mitglied = await admin.GetFromJsonAsync<BenutzerDto>("/api/admin/users/2");
        var fehlt = await admin.GetAsync("/api/admin/users/99999");

        Assert.Equal("mitglied", mitglied!.Benutzername);
        Assert.Equal(HttpStatusCode.NotFound, fehlt.StatusCode);
    }

    [Fact]
    public async Task Aendern_NameEmailPasswortUndLokAdressen()
    {
        var admin = await AlsAdmin();
        var neu = await Anlegen(admin, NeuerBenutzer("emil"));

        var antwort = await admin.PatchAsJsonAsync($"/api/admin/users/{neu.BenutzerID}", new
        {
            benutzername = "emil2",
            email = "emil2@test.at",
            passwort = "neuesPasswort1",
            lokAdresseVon = 700,
            lokAdresseBis = 799
        });

        Assert.Equal(HttpStatusCode.OK, antwort.StatusCode);
        var geaendert = await antwort.Content.ReadFromJsonAsync<BenutzerDto>();
        Assert.Equal(("emil2", "emil2@test.at", 700, 799),
            (geaendert!.Benutzername, geaendert.Email, geaendert.LokAdresseVon!.Value, geaendert.LokAdresseBis!.Value));
        Assert.Equal(neu.Beitrittsdatum, geaendert.Beitrittsdatum);

        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().LoginAsync("emil2", "sicheresPasswort")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await factory.CreateClient().LoginAsync("emil2", "neuesPasswort1")).StatusCode);
    }

    [Fact]
    public async Task Aendern_LokAdressenEntfernen()
    {
        var admin = await AlsAdmin();
        var neu = await Anlegen(admin, NeuerBenutzer("frieda", 800, 899));

        var antwort = await admin.PatchAsJsonAsync($"/api/admin/users/{neu.BenutzerID}", new { lokAdressenEntfernen = true });

        var geaendert = await antwort.Content.ReadFromJsonAsync<BenutzerDto>();
        Assert.Null(geaendert!.LokAdresseVon);
        Assert.Null(geaendert.LokAdresseBis);
    }

    [Fact]
    public async Task Aendern_Beitrittsdatum_Liefert422()
    {
        var admin = await AlsAdmin();

        var antwort = await admin.PatchAsJsonAsync("/api/admin/users/2", new { beitrittsdatum = "2020-01-01" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, antwort.StatusCode);
        var mitglied = await admin.GetFromJsonAsync<BenutzerDto>("/api/admin/users/2");
        Assert.Equal(new DateOnly(2025, 9, 1), mitglied!.Beitrittsdatum);
    }

    [Fact]
    public async Task Aendern_AufVergebeneEmail_Liefert409()
    {
        var admin = await AlsAdmin();
        var neu = await Anlegen(admin, NeuerBenutzer("gustav"));

        var antwort = await admin.PatchAsJsonAsync($"/api/admin/users/{neu.BenutzerID}", new { email = "mitglied@svve.local" });

        Assert.Equal(HttpStatusCode.Conflict, antwort.StatusCode);
    }

    [Fact]
    public async Task Aendern_EigeneAdminRolleEntziehen_Liefert409()
    {
        var admin = await AlsAdmin();

        var antwort = await admin.PatchAsJsonAsync("/api/admin/users/1", new { rolle = "Mitglied" });

        Assert.Equal(HttpStatusCode.Conflict, antwort.StatusCode);
    }

    [Fact]
    public async Task Loeschen_EntferntBenutzer()
    {
        var admin = await AlsAdmin();
        var neu = await Anlegen(admin, NeuerBenutzer("hanna"));

        var loeschen = await admin.DeleteAsync($"/api/admin/users/{neu.BenutzerID}");
        var danach = await admin.GetAsync($"/api/admin/users/{neu.BenutzerID}");

        Assert.Equal(HttpStatusCode.NoContent, loeschen.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, danach.StatusCode);
    }

    [Fact]
    public async Task Loeschen_EigenesKonto_Liefert409()
    {
        var admin = await AlsAdmin();

        var antwort = await admin.DeleteAsync("/api/admin/users/1");

        Assert.Equal(HttpStatusCode.Conflict, antwort.StatusCode);
    }

    [Fact]
    public async Task Loeschen_Unbekannt_Liefert404()
    {
        var admin = await AlsAdmin();

        var antwort = await admin.DeleteAsync("/api/admin/users/99999");

        Assert.Equal(HttpStatusCode.NotFound, antwort.StatusCode);
    }

    [Fact]
    public async Task Mitglied_DarfNichtsAnlegenAendernOderLoeschen()
    {
        var mitglied = await factory.CreateClient().AngemeldetAlsAsync("mitglied", "mitglied");

        var anlegen = await mitglied.PostAsJsonAsync("/api/admin/users", NeuerBenutzer("ida"));
        var aendern = await mitglied.PatchAsJsonAsync("/api/admin/users/2", new { vorname = "Hacker" });
        var loeschen = await mitglied.DeleteAsync("/api/admin/users/1");

        Assert.All([anlegen, aendern, loeschen], a => Assert.Equal(HttpStatusCode.Forbidden, a.StatusCode));
    }
}
