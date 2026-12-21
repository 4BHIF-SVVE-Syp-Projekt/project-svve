using System.Security.Claims;

namespace Backend.Auth;

public static class ClaimsPrincipalExtensions
{
    public static int BenutzerId(this ClaimsPrincipal benutzer) =>
        int.Parse(benutzer.FindFirstValue(TokenClaims.BenutzerId)
                  ?? throw new InvalidOperationException("Token enthält keine BenutzerID."));
}
