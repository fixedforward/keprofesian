# Profesi Jemaat

A public list where church members can look up each other's work.

- A member signs up with their name, phone number and email.
- The app checks the sign-up against the **master list**, the church's member xlsx (e.g. `GPIB Workship Database Sept 2026.xlsx`).
  - Phone and name match an active row → the profile is saved as `Pending` and a code is emailed. The right code makes it live.
  - Anything else → rejected with `no_master_match`, and nothing is saved.
- A member logs in with their email or phone and a code, and can then edit or delete their own profile.
- An admin uploads a new master list when the church sends one.

## Stack

- `src/ProfesiJemaat.Api`: ASP.NET Core (.NET 10) host: controllers, admin login, error filter, `Program.cs`. References Services and Core.
- `src/ProfesiJemaat.Common`: small helpers with no app logic and no packages (`TrimToNull`, `PhoneNumberNormalizer`, `NameMatcher`) and the errors in `Errors/`.
  - A service reports an error by throwing `ServiceException`. The Api's `ServiceExceptionFilter` turns it into an HTTP status.
- `src/ProfesiJemaat.Services`: the services per feature with an interface (`Registration/`, `Profiles/`, `Admin/`, `MasterList/`, `Members/`, `Otp/`), plus the request and response types they use, and the ClosedXML master list parser and `MasterListWorkbook` (writes the sample xlsx). `AddServices()` registers them. References Core and Common.
- `src/ProfesiJemaat.Core`: the data, without services or HTTP.
  - EF Core + PostgreSQL (Npgsql) in `Data/` with the migrations.
  - The master list row types in `MasterList/`.
  - The one-time code table in `Otp/`.
- `web/`: React + Vite + TypeScript.
- `tests/`: xUnit unit tests (`ProfesiJemaat.Common.Tests`, `ProfesiJemaat.Services.Tests`) and integration tests (`ProfesiJemaat.Api.IntegrationTests`, a real Postgres in Docker via Testcontainers).

## Rules

Claude Code loads every file in `.claude/rules/` on its own.

- `app/`: how this app works.
  - [run-locally.md](.claude/rules/app/run-locally.md): install and run Postgres, the API and the React app.
  - [admin-account.md](.claude/rules/app/admin-account.md): how the first admin is created.
  - [master-list.md](.claude/rules/app/master-list.md): how a master list upload works.
  - [member-login.md](.claude/rules/app/member-login.md): roles, login codes and how they are sent.
  - [tests.md](.claude/rules/app/tests.md): run the tests and the linter.
  - [database.md](.claude/rules/app/database.md): add an EF Core migration.
  - [member-data.md](.claude/rules/app/member-data.md): never commit member data.
  - [publish-azure.md](.claude/rules/app/publish-azure.md): publish to Azure Container Apps with Neon Postgres.
- `code/`: how to write and change code.
  - [fixing-tests.md](.claude/rules/code/fixing-tests.md): "fix the tests" means fix the tests, not the code.
  - [comments.md](.claude/rules/code/comments.md): no comments unless needed.
  - [csharp.md](.claude/rules/code/csharp.md): C# only (`Count` checks, namespaces, unused usings, `Async` names).
  - [reuse.md](.claude/rules/code/reuse.md): reuse or extend code before writing new code.
  - [integration-tests.md](.claude/rules/code/integration-tests.md): add an integration test for new features.
  - [git-attribution.md](.claude/rules/code/git-attribution.md): no Claude as commit or PR author.
  - [aws-terraform.md](.claude/rules/code/aws-terraform.md): AWS and Terraform are read-only.
