using Backend.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Backend.Tests;

public class SvveApiFactory : WebApplicationFactory<Program>
{
    private readonly string datenbankName = $"svve-test-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:SvveDb", "Server=nicht-verwendet");
        builder.UseSetting("Jwt:Key", "test-schluessel-mit-mindestens-32-zeichen-laenge");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<SvveDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<SvveDbContext>>();
            services.AddDbContext<SvveDbContext>(options => options.UseInMemoryDatabase(datenbankName));

            using var scope = services.BuildServiceProvider().CreateScope();
            scope.ServiceProvider.GetRequiredService<SvveDbContext>().Database.EnsureCreated();
        });
    }
}
