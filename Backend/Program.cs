using Backend.Data;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<SvveDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SvveDb")
        ?? throw new InvalidOperationException(
            "Connection String 'SvveDb' fehlt. Backend/.env nach dem Muster von Backend/.env.example anlegen.")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<SvveDbContext>().Database.Migrate();
}

app.UseHttpsRedirection();

app.MapGet("/api/health", async (SvveDbContext db) => Results.Ok(new
{
    DatenbankErreichbar = await db.Database.CanConnectAsync(),
    AnzahlBenutzer = await db.Benutzer.CountAsync()
}));

app.Run();
