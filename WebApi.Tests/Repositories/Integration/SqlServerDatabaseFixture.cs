using Microsoft.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.Repositories.Integration
{
    // Creates the storeDB_Tests database once for all integration tests and deletes it when they finish.
    // Set the TEST_SQL_SERVER environment variable to run against another server (e.g. srv2\pupils).
    public class SqlServerDatabaseFixture : IAsyncLifetime
    {
        private const string DefaultServer = "DESKTOP-4G5A9E";
        private const string DatabaseName = "storeDB_Tests";

        public string ConnectionString { get; } =
            $"Data Source={Environment.GetEnvironmentVariable("TEST_SQL_SERVER") ?? DefaultServer};" +
            $"Initial Catalog={DatabaseName};Integrated Security=True;Trust Server Certificate=True";

        public storeDBContext CreateContext() =>
            new(new DbContextOptionsBuilder<storeDBContext>().UseSqlServer(ConnectionString).Options);

        public async Task InitializeAsync()
        {
            await using storeDBContext context = CreateContext();
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();
        }

        public async Task DisposeAsync()
        {
            await using storeDBContext context = CreateContext();
            await context.Database.EnsureDeletedAsync();
        }
    }

    [CollectionDefinition(Name)]
    public class SqlServerCollection : ICollectionFixture<SqlServerDatabaseFixture>
    {
        public const string Name = "SqlServer";
    }

    // Base class for integration tests: each test runs inside a transaction that is never committed,
    // so everything it writes is rolled back and tests can't see each other's data.
    public abstract class SqlServerIntegrationTest : IDisposable
    {
        protected storeDBContext Context { get; }

        protected SqlServerIntegrationTest(SqlServerDatabaseFixture database)
        {
            Context = database.CreateContext();
            Context.Database.BeginTransaction();
        }

        public void Dispose()
        {
            Context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
