using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Xunit;

namespace LeonidaScoutAPI.Tests.Api;

// runs the real API in memory with its own database file
public class LeonidaScoutFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath;

    public LeonidaScoutFactory()
    {
        _databasePath = Path.Combine(Path.GetTempPath(), "leonida-tests-" + Guid.NewGuid().ToString("N") + ".db");

        // Program reads these before the app is built, so they go in as environment variables
        Environment.SetEnvironmentVariable("ConnectionStrings__LeonidaScout", "Data Source=" + _databasePath);
        Environment.SetEnvironmentVariable("RateLimit__PermitLimit", "1000");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        // sqlite keeps the file open until the pool is cleared
        SqliteConnection.ClearAllPools();

        try
        {
            File.Delete(_databasePath);
        }
        catch (IOException)
        {
            // it's only a temp file, fine if it stays
        }
    }
}

// all the API tests share one app and run one after the other
[CollectionDefinition("Api")]
public class ApiCollection : ICollectionFixture<LeonidaScoutFactory>
{
}
