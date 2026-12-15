# Admin account

- At start, if there is no admin yet, the API creates one from `Admin:Email` and `Admin:Password`.
- Development: `appsettings.Development.json` holds a dev-only admin (`admin@local.test`).
- Anywhere else: set real values with user-secrets or environment variables. Never put them in `appsettings.json`.
  ```bash
  dotnet user-secrets --project src/ProfesiJemaat.Api set "Admin:Email" "you@example.com"
  ```
  For a server, use `Admin__Email` and `Admin__Password` environment variables.
- The admin is only created when there is none yet. Changing the config later does not change an existing admin.
