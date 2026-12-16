# Run it locally

You need the .NET 10 SDK, Node 24 and Docker (e.g. Rancher Desktop).

```bash
dotnet tool restore
npm --prefix web install
docker compose up -d db
```

`docker compose up -d db` starts a local Postgres 17 on port 5432 (data in the `pgdata` volume).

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
- **Option 3: all in Docker** (no .NET or Node needed): `docker compose up -d`.
  - It builds the same Dockerfile as production (React app + API) and runs it next to the database, but in `Development` and with `VITE_DEV_LOGIN=true`.
  - Open http://localhost:8080/admin and click the dev login button, or log in with the dev admin from `appsettings.Development.json`.
  - `pull_policy: build` makes every `docker compose up` rebuild the image, so a code change needs no `--build`.
  - `docker compose up --watch` rebuilds and restarts `app` on every save in `src/` or `web/`. One rebuild takes a while; for fast feedback use Option 2.

The database is created and migrated when the API starts. The dev connection string is in `appsettings.Development.json`.
