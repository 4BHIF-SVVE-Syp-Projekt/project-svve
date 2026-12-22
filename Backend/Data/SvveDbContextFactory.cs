using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Backend.Data;

public class SvveDbContextFactory : IDesignTimeDbContextFactory<SvveDbContext>
{
    private const string StandardConnectionString =
        "Server=localhost;Database=SVVE;Trusted_Connection=True;TrustServerCertificate=True";

    public SvveDbContext CreateDbContext(string[] args)
    {
        Env.TraversePath().Load();

        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__SvveDb")
                               ?? StandardConnectionString;

        var options = new DbContextOptionsBuilder<SvveDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new SvveDbContext(options);
    }
}
