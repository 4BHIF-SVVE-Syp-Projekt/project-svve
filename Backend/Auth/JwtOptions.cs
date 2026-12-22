namespace Backend.Auth;

public class JwtOptions
{
    public const string Abschnitt = "Jwt";

    public string Key { get; set; } = "";
    public string Issuer { get; set; } = "svve-backend";
    public string Audience { get; set; } = "svve-frontend";
    public int GueltigkeitInMinuten { get; set; } = 480;
}
