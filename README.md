# Profesi Jemaat

A public list where church members can look up each other's work.

- A member signs up with their name and phone number.
- The app checks the sign-up against the **master list**, the church's member xlsx (e.g. `GPIB Workship Database Sept 2026.xlsx`).
  - Phone and name match an active row → the profile is live right away.
  - Anything else → rejected with `no_master_match`, and nothing is saved.
- An admin uploads a new master list when the church sends one.

## Stack

- `src/ProfesiJemaat.Api`: ASP.NET Core (.NET 10) controllers, EF Core + SQLite (`app.db`), ClosedXML.
- `web/`: React + Vite + TypeScript.
- `tests/`: xUnit unit tests (`ProfesiJemaat.Api.Tests`) and integration tests (`ProfesiJemaat.Api.IntegrationTests`, SQLite in-memory).

## Run it locally

You need the .NET 10 SDK and Node 24.

```bash
dotnet tool restore
npm --prefix web install
```

- **Option 1: one site** (the API serves the built React app):
  ```bash
  npm --prefix web run build
  dotnet run --project src/ProfesiJemaat.Api --launch-profile http
  ```
  Open http://localhost:5077.
- **Option 2: React hot reload**: run the API as above, and also run:
  ```bash
  npm --prefix web run dev
  ```
  Open http://localhost:5173. Vite sends `/api` calls on to port 5077.

The database (`src/ProfesiJemaat.Api/app.db`) is created and migrated when the API starts.

## Admin account

- At start, if there is no admin yet, the API creates one from `Admin:Email` and `Admin:Password`.
- Development: `appsettings.Development.json` holds a dev-only admin (`admin@local.test`).
- Anywhere else: set real values with user-secrets or environment variables. Never put them in `appsettings.json`.
  ```bash
  dotnet user-secrets --project src/ProfesiJemaat.Api set "Admin:Email" "you@example.com"
  ```
  For a server, use `Admin__Email` and `Admin__Password` environment variables.
- The admin is only created when there is none yet. Changing the config later does not change an existing admin.

## Upload the master list

- Go to http://localhost:5077/admin, log in, choose the xlsx and click **Upload**.
- The first sheet needs a header row with a `No.Contact` column. Title rows above it are fine.
- Rows are matched by phone number:
  - a new phone is added
  - a known phone is updated
  - an active member missing from the file becomes inactive (they can't sign up any more, and an existing profile stays)
- Bad rows (bad phone, no name, duplicate phone) are skipped and listed with their Excel row number.
- A file with no valid rows is rejected, so a wrong sheet can't deactivate everyone.

## Tests

```bash
dotnet test
npm --prefix web test -- --run
npm --prefix web run lint
```

Run one test class: `dotnet test tests/ProfesiJemaat.Api.IntegrationTests --filter "FullyQualifiedName~RegistrationsEndpointTests"`.

## Database changes

```bash
dotnet tool run dotnet-ef migrations add <Name> --project src/ProfesiJemaat.Api --output-dir Data/Migrations
```

## Never commit member data

- The xlsx and `app.db` hold real names, phone numbers and addresses.
- `.gitignore` blocks `*.xlsx` and `*.db`. Tests use fake people only.
