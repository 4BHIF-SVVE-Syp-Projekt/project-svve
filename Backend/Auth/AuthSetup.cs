using System.Text;
using Backend.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Backend.Auth;

public static class AuthSetup
{
    private const int MindestlaengeSchluesselInBytes = 32;

    public static IServiceCollection AddSvveAuth(this IServiceCollection services, IConfiguration konfiguration)
    {
        var jwt = konfiguration.GetSection(JwtOptions.Abschnitt).Get<JwtOptions>() ?? new JwtOptions();

        if (Encoding.UTF8.GetByteCount(jwt.Key) < MindestlaengeSchluesselInBytes)
        {
            throw new InvalidOperationException(
                $"Jwt:Key fehlt oder ist kürzer als {MindestlaengeSchluesselInBytes} Zeichen (appsettings.Development.json bzw. Jwt__Key in .env).");
        }

        services.Configure<JwtOptions>(konfiguration.GetSection(JwtOptions.Abschnitt));
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<TokenService>();
        services.AddScoped<IPasswordHasher<Benutzer>, PasswordHasher<Benutzer>>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(optionen =>
            {
                optionen.MapInboundClaims = false;
                optionen.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = TokenClaims.Benutzername,
                    RoleClaimType = TokenClaims.Rolle
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(Richtlinien.NurAdmin, richtlinie => richtlinie.RequireRole(nameof(Rolle.Admin)));

        return services;
    }
}
