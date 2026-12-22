using System.Net;
using System.Net.Http.Json;
using Backend.Dtos;

namespace Backend.Tests;

public class LokAdressTests
{
    private record FreierBlock(int Von, int Bis);

    private static async Task<(SvveApiFactory Factory, HttpClient Admin)> NeueUmgebung()
    {
        var factory = new SvveApiFactory();
        var admin = await factory.CreateClient().AngemeldetAlsAsync("admin", "admin");
        return (factory, admin);
    }

    private static async Task<int> BenutzerOhneLokAnlegen(HttpClient admin, string name)
    {
        var antwort = await admin.PostAsJsonAsync("/api/admin/users", new
        {
            benutzername = name,
            vorname = "V",
            nachname = "N",
            email = $"{name}@test.at",
            passwort = "sicheresPasswort"
        });
        antwort.EnsureSuccessStatusCode();
        return (await antwort.Content.ReadFromJsonAsync<BenutzerDto>())!.BenutzerID;
    }

    [Fact]
    public async Task Uebersicht_StandardIn100erBloeckenMitBelegung()
    {
        var (factory, admin) = await NeueUmgebung();
        using var _ = factory;

        var uebersicht = await admin.GetFromJsonAsync<LokUebersicht>("/api/admin/lok-adressen");

        Assert.Equal(100, uebersicht!.Schritt);
        Assert.Equal(100, uebersicht.Bloecke.Count);
        Assert.Equal((1, 99), (uebersicht.Bloecke[0].Von, uebersicht.Bloecke[0].Bis));
        Assert.Equal((9900, 9999), (uebersicht.Bloecke[^1].Von, uebersicht.Bloecke[^1].Bis));
        Assert.Equal("admin", uebersicht.Bloecke[0].BelegtDurch.Single().Benutzername);
        Assert.Equal("mitglied", uebersicht.Bloecke[1].BelegtDurch.Single().Benutzername);
        Assert.True(uebersicht.Bloecke[2].Frei);
        Assert.Equal(98, uebersicht.AnzahlFrei);
    }

    [Fact]
    public async Task Uebersicht_MitStartEndeUndEigenemSchritt()
    {
        var (factory, admin) = await NeueUmgebung();
        using var _ = factory;

        var uebersicht = await admin.GetFromJsonAsync<LokUebersicht>("/api/admin/lok-adressen?start=150&ende=420&schritt=50");

        Assert.Equal(
            [(150, 199), (200, 249), (250, 299), (300, 349), (350, 399), (400, 420)],
            uebersicht!.Bloecke.Select(b => (b.Von, b.Bis)));
        Assert.False(uebersicht.Bloecke[0].Frei);
        Assert.All(uebersicht.Bloecke.Skip(1), b => Assert.True(b.Frei));
    }

    [Theory]
    [InlineData("start=0", "start")]
    [InlineData("ende=10000", "ende")]
    [InlineData("start=500&ende=100", "ende")]
    [InlineData("schritt=0", "schritt")]
    [InlineData("schritt=1", "schritt")]
    public async Task Uebersicht_MitUngueltigenGrenzen_Liefert400(string abfrage, string feld)
    {
        var (factory, admin) = await NeueUmgebung();
        using var _ = factory;

        var antwort = await admin.GetAsync($"/api/admin/lok-adressen?{abfrage}");

        Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
        Assert.Contains($"\"{feld}\"", await antwort.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData(100, 200, 299)]
    [InlineData(500, 500, 999)]
    [InlineData(10, 200, 209)]
    public async Task NaechsterFreier_FindetErstenFreienBlock(int groesse, int von, int bis)
    {
        var (factory, admin) = await NeueUmgebung();
        using var _ = factory;

        var block = await admin.GetFromJsonAsync<FreierBlock>($"/api/admin/lok-adressen/naechster-freier?groesse={groesse}");

        Assert.Equal((von, bis), (block!.Von, block.Bis));
    }

    [Fact]
    public async Task Vergeben_OhneAngaben_GibtNaechsten100erBlock()
    {
        var (factory, admin) = await NeueUmgebung();
        using var _ = factory;
        var erster = await BenutzerOhneLokAnlegen(admin, "erster");
        var zweiter = await BenutzerOhneLokAnlegen(admin, "zweiter");

        var a = await (await admin.PostAsJsonAsync($"/api/admin/users/{erster}/lok-adressen", new { }))
            .Content.ReadFromJsonAsync<BenutzerDto>();
        var b = await (await admin.PostAsJsonAsync($"/api/admin/users/{zweiter}/lok-adressen", new { }))
            .Content.ReadFromJsonAsync<BenutzerDto>();

        Assert.Equal((200, 299), (a!.LokAdresseVon!.Value, a.LokAdresseBis!.Value));
        Assert.Equal((300, 399), (b!.LokAdresseVon!.Value, b.LokAdresseBis!.Value));
    }

    [Fact]
    public async Task Vergeben_MitEigenerGroesse()
    {
        var (factory, admin) = await NeueUmgebung();
        using var _ = factory;
        var id = await BenutzerOhneLokAnlegen(admin, "klein");

        var antwort = await admin.PostAsJsonAsync($"/api/admin/users/{id}/lok-adressen", new { groesse = 20 });

        var benutzer = await antwort.Content.ReadFromJsonAsync<BenutzerDto>();
        Assert.Equal((200, 219), (benutzer!.LokAdresseVon!.Value, benutzer.LokAdresseBis!.Value));
    }

    [Fact]
    public async Task Vergeben_MitEigenemBereich()
    {
        var (factory, admin) = await NeueUmgebung();
        using var _ = factory;
        var id = await BenutzerOhneLokAnlegen(admin, "eigen");

        var antwort = await admin.PostAsJsonAsync($"/api/admin/users/{id}/lok-adressen", new { von = 1234, bis = 1250 });

        Assert.Equal(HttpStatusCode.OK, antwort.StatusCode);
        var benutzer = await antwort.Content.ReadFromJsonAsync<BenutzerDto>();
        Assert.Equal((1234, 1250), (benutzer!.LokAdresseVon!.Value, benutzer.LokAdresseBis!.Value));
    }

    [Fact]
    public async Task Vergeben_EigenerBereichUeberschneidetSich_Liefert409()
    {
        var (factory, admin) = await NeueUmgebung();
        using var _ = factory;
        var id = await BenutzerOhneLokAnlegen(admin, "konflikt");

        var antwort = await admin.PostAsJsonAsync($"/api/admin/users/{id}/lok-adressen", new { von = 150, bis = 160 });

        Assert.Equal(HttpStatusCode.Conflict, antwort.StatusCode);
        Assert.Contains("mitglied (100–199)", await antwort.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Vergeben_EigenenBereichNeuSetzen_IgnoriertEigeneAlteAdressen()
    {
        var (factory, admin) = await NeueUmgebung();
        using var _ = factory;

        var antwort = await admin.PostAsJsonAsync("/api/admin/users/2/lok-adressen", new { von = 150, bis = 249 });

        Assert.Equal(HttpStatusCode.OK, antwort.StatusCode);
    }

    public static TheoryData<object> UngueltigeVergaben => new()
    {
        new { von = 0, bis = 10 },
        new { von = 500 },
        new { von = 600, bis = 500 },
        new { von = 9990, bis = 10010 },
        new { groesse = 0 },
        new { groesse = 100, von = 500, bis = 599 }
    };

    [Theory]
    [MemberData(nameof(UngueltigeVergaben))]
    public async Task Vergeben_MitUngueltigenAngaben_Liefert400(object anfrage)
    {
        var (factory, admin) = await NeueUmgebung();
        using var _ = factory;
        var id = await BenutzerOhneLokAnlegen(admin, "falsch");

        var antwort = await admin.PostAsJsonAsync($"/api/admin/users/{id}/lok-adressen", anfrage);

        Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
    }

    [Fact]
    public async Task Vergeben_UnbekannterBenutzer_Liefert404()
    {
        var (factory, admin) = await NeueUmgebung();
        using var _ = factory;

        var antwort = await admin.PostAsJsonAsync("/api/admin/users/99999/lok-adressen", new { });

        Assert.Equal(HttpStatusCode.NotFound, antwort.StatusCode);
    }

    [Fact]
    public async Task Mitglied_DarfLokAdressenWederSehenNochVergeben()
    {
        using var factory = new SvveApiFactory();
        var mitglied = await factory.CreateClient().AngemeldetAlsAsync("mitglied", "mitglied");

        var uebersicht = await mitglied.GetAsync("/api/admin/lok-adressen");
        var vergeben = await mitglied.PostAsJsonAsync("/api/admin/users/2/lok-adressen", new { von = 5000, bis = 5099 });

        Assert.Equal(HttpStatusCode.Forbidden, uebersicht.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, vergeben.StatusCode);
    }
}
