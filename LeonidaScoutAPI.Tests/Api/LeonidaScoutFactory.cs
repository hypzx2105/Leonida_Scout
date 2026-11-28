using Microsoft.AspNetCore.Mvc.Testing;

namespace LeonidaScoutAPI.Tests.Api;

// runs the API in memory with its own database so my real one isn't touched
public class LeonidaScoutFactory : WebApplicationFactory<Program>
{
    public LeonidaScoutFactory()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), "leonida-tests-" + Guid.NewGuid().ToString("N") + ".db");

        // Program reads the connection string before the app is built, so it goes in as an environment variable
        Environment.SetEnvironmentVariable("ConnectionStrings__LeonidaScout", "Data Source=" + databasePath);
    }
}

// the API tests share one app and run one after the other
[CollectionDefinition("Api")]
public class ApiCollection : ICollectionFixture<LeonidaScoutFactory>
{
}
