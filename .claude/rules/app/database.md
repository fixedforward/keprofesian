# Database changes

```bash
dotnet tool run dotnet-ef migrations add <Name> --project src/ProfesiJemaat.Core --startup-project src/ProfesiJemaat.Api --output-dir Data/Migrations
```

- `AppDbContext` and the migrations live in Core. The Api is the startup project, because it reads the connection string.
