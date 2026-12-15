# Tests

The integration tests need Docker running: they start one Postgres container for the whole run, with a fresh database per test.

```bash
dotnet test
npm --prefix web test -- --run
npm --prefix web run lint
```

Run one test class: `dotnet test tests/ProfesiJemaat.Api.IntegrationTests --filter "FullyQualifiedName~RegistrationsEndpointTests"`.
