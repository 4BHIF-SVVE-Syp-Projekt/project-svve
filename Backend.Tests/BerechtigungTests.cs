using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Backend.Dtos;

namespace Backend.Tests;

public class BerechtigungTests(SvveApiFactory factory) : IClassFixture<SvveApiFactory>
{
    [Theory]
    [InlineData("/api/users/me")]
    [InlineData("/api/admin/users")]
    public async Task OhneToken_Liefert401(string pfad)
    {
        var antwort = await factory.CreateClient().GetAsync(pfad);

        Assert.Equal(HttpStatusCode.Unauthorized, antwort.StatusCode);
    }

    [Fact]
    public async Task UngueltigerToken_Liefert401()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "kein.echter.token");

        var antwort = await client.GetAsync("/api/users/me");

        Assert.Equal(HttpStatusCode.Unauthorized, antwort.StatusCode);
    }

    [Fact]
    public async Task Mitglied_SiehtNurEigeneDaten()
    {
        var client = await factory.CreateClient().AngemeldetAlsAsync("mitglied", "mitglied");

        var ich = await client.GetFromJsonAsync<BenutzerDto>("/api/users/me");

        Assert.Equal("mitglied", ich!.Benutzername);
        Assert.Equal(2, ich.BenutzerID);
    }

    [Fact]
    public async Task Mitglied_DarfAdminEndpunkteNicht_Liefert403()
    {
        var client = await factory.CreateClient().AngemeldetAlsAsync("mitglied", "mitglied");

        var antwort = await client.GetAsync("/api/admin/users");

        Assert.Equal(HttpStatusCode.Forbidden, antwort.StatusCode);
    }

    [Fact]
    public async Task Admin_DarfAdminEndpunkte()
    {
        var client = await factory.CreateClient().AngemeldetAlsAsync("admin", "admin");

        var benutzer = await client.GetFromJsonAsync<List<BenutzerDto>>("/api/admin/users");

        Assert.Equal(["admin", "mitglied"], benutzer!.Select(b => b.Benutzername));
    }

    [Fact]
    public async Task Admin_SiehtBeiMeAuchNurSichSelbst()
    {
        var client = await factory.CreateClient().AngemeldetAlsAsync("admin", "admin");

        var ich = await client.GetFromJsonAsync<BenutzerDto>("/api/users/me");

        Assert.Equal("admin", ich!.Benutzername);
    }
}
