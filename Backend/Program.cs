using Backend.Auth;
using Backend.Data;
using Backend.Endpoints;
using Backend.Services;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

const string FrontendCors = "Frontend";

builder.Services.AddOpenApi();
builder.Services.AddDbContext<SvveDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SvveDb")
        ?? throw new InvalidOperationException(
            "Connection String 'SvveDb' fehlt. Backend/.env nach dem Muster von Backend/.env.example anlegen.")));
builder.Services.AddSvveAuth(builder.Configuration);
builder.Services.AddScoped<LokAdressService>();
builder.Services.AddScoped<MonatsstatusService>();
builder.Services.AddCors(cors => cors.AddPolicy(FrontendCors, richtlinie => richtlinie
    .WithOrigins(builder.Configuration.GetSection("Cors:Frontend").Get<string[]>() ?? ["http://localhost:4200"])
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<SvveDbContext>().Database.Migrate();
}

app.UseHttpsRedirection();
app.UseCors(FrontendCors);
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/health", async (SvveDbContext db) => Results.Ok(new
{
    DatenbankErreichbar = await db.Database.CanConnectAsync(),
    AnzahlBenutzer = await db.Benutzer.CountAsync()
}));

app.MapAuthEndpoints();
app.MapBenutzerEndpoints();
app.MapAdminEndpoints();
app.MapLokAdressEndpoints();
app.MapMonatsstatusEndpoints();

app.Run();

public partial class Program;
