using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Npgsql;
using Respawn;

namespace Evently.Tests.Modules.Attendance.IntegrationTests.Abstractions;

public class IntegrationTestWebAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // Services from test/compose/docker-compose.tests.yml, started as one Docker Compose project
    // named evently-tests-attendance-<random>, so Docker Desktop shows the containers grouped and named
    private readonly ComposeContainer _composeContainer = new ComposeBuilder("docker:29.8.1-cli")
        .WithComposeFile(Path.Combine("compose", "docker-compose.tests.yml"))
        .WithProjectNamePrefix("evently-tests-attendance")
        .WithService("database", "document-db", "cache", "queue")
        .WithExposedService("database", 5432, Wait.ForUnixContainer().UntilContainerIsHealthy())
        .WithExposedService("document-db", 27017, Wait.ForUnixContainer().UntilContainerIsHealthy())
        .WithExposedService("cache", 6379, Wait.ForUnixContainer().UntilContainerIsHealthy())
        .WithExposedService("queue", 5672, Wait.ForUnixContainer().UntilContainerIsHealthy())
        .Build();

    // One test stack at a time on this machine: every integration test project waits for this lock before starting its containers.
    // A lock file instead of a named Mutex, because a Mutex must be released by the thread that took it and await can resume on another one
    private static readonly string StackLockPath = Path.Combine(Path.GetTempPath(), "evently-integration-tests.lock");

    private FileStream? _stackLock;

    private Respawner? _respawner;

    private string DatabaseConnectionString =>
        $"Host={_composeContainer.GetServiceHost("database", 5432)};Port={_composeContainer.GetServicePort("database", 5432)};Database=evently;Username=postgres;Password=postgres";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Environment.SetEnvironmentVariable("ConnectionStrings:Database", DatabaseConnectionString);
        Environment.SetEnvironmentVariable("ConnectionStrings:Mongo", $"mongodb://{_composeContainer.GetServiceHost("document-db", 27017)}:{_composeContainer.GetServicePort("document-db", 27017)}");
        Environment.SetEnvironmentVariable("ConnectionStrings:Cache", $"{_composeContainer.GetServiceHost("cache", 6379)}:{_composeContainer.GetServicePort("cache", 6379)}");
        Environment.SetEnvironmentVariable("ConnectionStrings:Queue", $"amqp://guest:guest@{_composeContainer.GetServiceHost("queue", 5672)}:{_composeContainer.GetServicePort("queue", 5672)}/");
    }

    // Empties every table of the attendance schema except the migrations history, and every collection of the attendance
    // MongoDB database (the read models), so a test can start from a known state.
    // Safe only because the tests of this project run one at a time: they all share IntegrationTestCollection
    public async Task ResetDatabaseAsync()
    {
        // Respawn reads the tables from the database: they exist once the host has started and applied the migrations
        _ = Services;

        await using var connection = new NpgsqlConnection(DatabaseConnectionString);
        await connection.OpenAsync();

        _respawner ??= await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["attendance"],
            TablesToIgnore = ["__EFMigrationsHistory"]
        });

        await _respawner.ResetAsync(connection);

        // Emptied, not dropped: the collections, and any index on them, survive the reset
        IMongoDatabase documentDb = Services.GetRequiredService<IMongoClient>().GetDatabase("attendance");

        foreach (string collectionName in await (await documentDb.ListCollectionNamesAsync()).ToListAsync())
        {
            await documentDb.GetCollection<BsonDocument>(collectionName).DeleteManyAsync(FilterDefinition<BsonDocument>.Empty);
        }
    }

    public async Task InitializeAsync()
    {
        _stackLock = await AcquireStackLockAsync();

        await _composeContainer.StartAsync();
    }

    public new async Task DisposeAsync()
    {
        try
        {
            await _composeContainer.StopAsync();
        }
        finally
        {
            // Released even if stopping fails: Visual Studio can keep the test process alive between runs
            if (_stackLock is not null)
            {
                await _stackLock.DisposeAsync();
            }
        }
    }

    private static async Task<FileStream> AcquireStackLockAsync()
    {
        while (true)
        {
            try
            {
                // FileShare.None: the OS refuses every other open until this stream is disposed or the process exits
                return new FileStream(StackLockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                await Task.Delay(TimeSpan.FromSeconds(1));
            }
        }
    }
}
