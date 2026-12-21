using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Backend.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Backend.Auth;

public class TokenService(IOptions<JwtOptions> optionen, TimeProvider zeit)
{
    public (string Token, DateTimeOffset LaeuftAbUm) ErstelleToken(Benutzer benutzer)
    {
        var jwt = optionen.Value;
        var laeuftAbUm = zeit.GetUtcNow().AddMinutes(jwt.GueltigkeitInMinuten);

        var claims = new[]
        {
            new Claim(TokenClaims.BenutzerId, benutzer.BenutzerID.ToString()),
            new Claim(TokenClaims.Benutzername, benutzer.Benutzername),
            new Claim(TokenClaims.Rolle, benutzer.Rolle.ToString())
        };

        var schluessel = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
        var token = new JwtSecurityToken(
            issuer: jwt.Issuer,
            audience: jwt.Audience,
            claims: claims,
            expires: laeuftAbUm.UtcDateTime,
            signingCredentials: new SigningCredentials(schluessel, SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(token), laeuftAbUm);
    }
}
