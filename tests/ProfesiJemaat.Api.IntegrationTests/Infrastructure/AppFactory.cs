using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Services.Admin;
using ProfesiJemaat.Services.Members;
using ProfesiJemaat.Services.Otp;
using Testcontainers.PostgreSql;

namespace ProfesiJemaat.Api.IntegrationTests.Infrastructure;

public sealed class AppFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@test.local";
    public const string AdminPassword = "Test-Only-Admin-Pw-1";

    private static readonly PostgreSqlContainer Container = new PostgreSqlBuilder("public.ecr.aws/docker/library/postgres:17-alpine").Build();
    private static readonly SemaphoreSlim ContainerLock = new(1, 1);
    private static bool _containerStarted;

    private readonly string _connectionString;
    private readonly string _environment;
    private readonly IReadOnlyDictionary<string, string?> _settings;

    public AppFactory(string environment = "Testing", IReadOnlyDictionary<string, string?>? settings = null)
    {
        _environment = environment;
        _settings = settings ?? new Dictionary<string, string?>();
        EnsureContainerStartedAsync().GetAwaiter().GetResult();
        var databaseName = $"test_{Guid.NewGuid():N}";
        _connectionString = new NpgsqlConnectionStringBuilder(Container.GetConnectionString())
        {
            Database = databaseName,
        }.ConnectionString;
    }

    public FakeOtpSender OtpSender { get; } = new();

    public HttpClient CreateApiClient() =>
        CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });

    public async Task LoginAsAdminAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/admin/login",
            new LoginRequest(AdminEmail, AdminPassword));
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    public async Task LoginAsMemberAsync(HttpClient client, string identifier = TestData.MemberEmail)
    {
        var codeResponse = await client.PostAsJsonAsync("/api/members/login/code", new MemberLoginCodeRequest(identifier));
        Assert.Equal(HttpStatusCode.NoContent, codeResponse.StatusCode);
        var code = OtpSender.Sent[^1].Code;
        var response = await client.PostAsJsonAsync("/api/members/login", new MemberLoginRequest(identifier, code));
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
        builder.UseSetting("Resend:ApiKey", "re_test_only");
        builder.UseSetting("Resend:From", "Profesi Jemaat <noreply@example.test>");
        foreach (var (key, value) in _settings)
        {
            builder.UseSetting(key, value);
        }

        builder.ConfigureTestServices(services => services.AddSingleton<IOtpSender>(OtpSender));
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
