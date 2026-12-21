using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using Backend.Dtos;

namespace Backend.Tests;

public class AuthTests(SvveApiFactory factory) : IClassFixture<SvveApiFactory>
{
    [Fact]
    public async Task Login_MitRichtigemPasswort_LiefertTokenMitRolle()
    {
        var antwort = await factory.CreateClient().LoginAsync("admin", "admin");

        Assert.Equal(HttpStatusCode.OK, antwort.StatusCode);
        var login = await antwort.Content.ReadFromJsonAsync<LoginAntwort>();
        Assert.Equal("admin", login!.Benutzer.Benutzername);

        var token = new JwtSecurityTokenHandler().ReadJwtToken(login.Token);
        Assert.Equal("Admin", token.Claims.Single(c => c.Type == "role").Value);
        Assert.Equal("1", token.Claims.Single(c => c.Type == "sub").Value);
    }

    [Fact]
    public async Task Login_MitEmailStattBenutzername_Funktioniert()
    {
        var antwort = await factory.CreateClient().LoginAsync("mitglied@svve.local", "mitglied");

        Assert.Equal(HttpStatusCode.OK, antwort.StatusCode);
    }

    [Theory]
    [InlineData("admin", "falsch")]
    [InlineData("gibtsnicht", "admin")]
    [InlineData("", "")]
    public async Task Login_MitFalschenDaten_Liefert401(string benutzername, string passwort)
    {
        var antwort = await factory.CreateClient().LoginAsync(benutzername, passwort);

        Assert.Equal(HttpStatusCode.Unauthorized, antwort.StatusCode);
    }

    [Fact]
    public async Task LoginAntwort_EnthaeltKeinenPasswortHash()
    {
        var antwort = await factory.CreateClient().LoginAsync("admin", "admin");

        var json = await antwort.Content.ReadAsStringAsync();
        Assert.DoesNotContain("passwort", json, StringComparison.OrdinalIgnoreCase);
    }
}
