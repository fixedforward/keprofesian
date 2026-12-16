using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Services.Admin;
using Testcontainers.PostgreSql;

namespace ProfesiJemaat.Api.IntegrationTests.Infrastructure;

public sealed class AppFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@test.local";
    public const string AdminPassword = "Test-Only-Admin-Pw-1";

    private static readonly PostgreSqlContainer Container = new PostgreSqlBuilder("postgres:17-alpine").Build();
    private static readonly SemaphoreSlim ContainerLock = new(1, 1);
    private static bool _containerStarted;

    private readonly string _connectionString;
    private readonly string _environment;

    public AppFactory(string environment = "Testing")
    {
        _environment = environment;
        EnsureContainerStartedAsync().GetAwaiter().GetResult();
        var databaseName = $"test_{Guid.NewGuid():N}";
        _connectionString = new NpgsqlConnectionStringBuilder(Container.GetConnectionString())
        {
            Database = databaseName,
        }.ConnectionString;
    }

    public HttpClient CreateApiClient() =>
        CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });

    public async Task LoginAsAdminAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/admin/login",
            new LoginRequest(AdminEmail, AdminPassword));
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    public async Task SeedAsync(Func<AppDbContext, Task> seed)
    {
        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await seed(db);
        await db.SaveChangesAsync();
    }

    public async Task<T> QueryAsync<T>(Func<AppDbContext, Task<T>> query)
    {
        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await query(db);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(_environment);
        builder.UseSetting("Admin:Email", AdminEmail);
        builder.UseSetting("Admin:Password", AdminPassword);
        builder.UseSetting("ConnectionStrings:Default", _connectionString);
    }

    private static async Task EnsureContainerStartedAsync()
    {
        await ContainerLock.WaitAsync();
        try
        {
            if (!_containerStarted)
            {
                await Container.StartAsync();
                _containerStarted = true;
            }
        }
        finally
        {
            ContainerLock.Release();
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            NpgsqlConnection.ClearAllPools();
        }
    }
}
