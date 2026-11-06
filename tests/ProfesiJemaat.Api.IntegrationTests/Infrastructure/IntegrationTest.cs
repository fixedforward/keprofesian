namespace ProfesiJemaat.Api.IntegrationTests.Infrastructure;

public abstract class IntegrationTest : IDisposable
{
    protected IntegrationTest()
    {
        Factory = new AppFactory();
        Client = Factory.CreateApiClient();
    }

    protected AppFactory Factory { get; }

    protected HttpClient Client { get; }

    public void Dispose()
    {
        Client.Dispose();
        Factory.Dispose();
    }
}
