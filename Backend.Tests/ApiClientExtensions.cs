using System.Net.Http.Headers;
using System.Net.Http.Json;
using Backend.Dtos;

namespace Backend.Tests;

public static class ApiClientExtensions
{
    public static Task<HttpResponseMessage> LoginAsync(this HttpClient client, string benutzername, string passwort) =>
        client.PostAsJsonAsync("/api/auth/login", new LoginAnfrage(benutzername, passwort));

    public static async Task<HttpClient> AngemeldetAlsAsync(this HttpClient client, string benutzername, string passwort)
    {
        var antwort = await client.LoginAsync(benutzername, passwort);
        antwort.EnsureSuccessStatusCode();
        var login = await antwort.Content.ReadFromJsonAsync<LoginAntwort>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
        return client;
    }
}
