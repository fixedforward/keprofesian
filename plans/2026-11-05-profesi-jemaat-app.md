# Plan: Profesi Jemaat app (.NET API + React)

- **Status**: done (2026-11-06)
- **How we build**: all steps in one go. No review or red-run stops, at the user's request. Tests are still written per the contract.
- **Confirmed**: SQLite, ASP.NET Core controllers.
- **Open questions 1–4**: not answered, so we use the plan's defaults.
- **Ticket**: PJ-1
- **Main repo**: `/Users/aldo.sebastian/Documents/keprofesian`
- **Worktree**: `/Users/aldo.sebastian/Documents/keprofesian/.claude/worktrees/PJ-1-profesi-jemaat-app`
- **Branch**: `PJ-1-profesi-jemaat-app`
- **Base branch**: `main` (one empty first commit)
- **Where the change goes**: this repo only. No team-owned dependencies.

## Goal

- A public list where church members can look up each other's work ("Cari profesi jemaat").
- A member signs up with their name and phone number. No admin review.
- The app checks the sign-up against the **master list**, which is the church xlsx (e.g. `GPIB Workship Database Sept 2026.xlsx`).
  - Both the phone and the name match a row → the profile is live right away and anyone can find it.
  - Anything else → the sign-up is rejected and nothing is saved.
- An admin uploads a new master list xlsx when the church sends one.

## Decisions (from your answers)

- Check = **phone + name** match. The phone finds the row, and the name confirms it.
- No match → **rejected**, nothing saved.
- Master list → **admin uploads the xlsx** on an admin page.
- Repo → git init here, ticket key `PJ-1`.

## Choices I made (change them in review if you disagree)

- **One error for "phone not found" and "name wrong"**: `no_master_match`.
  - Why: two different errors would let anyone test which numbers belong to church members.
- **Member login and "edit my profile" are not in v1.**
  - In v1, a member fixes their profile like this: the admin removes it, then the member signs up again.
- **Email is optional.** Many older members may not use email.
- **Database: SQLite.** It is one file, free and easy to back up, and enough for a few hundred members. EF Core makes a later move to PostgreSQL or SQL Server easy.
- **No photo upload in v1.** Cards show the person's initials, like the demo does.
- **Real member data never goes into git.** `.gitignore` blocks `*.xlsx` and `*.db`. Tests only use fake people.
- **The UI is in Indonesian**, like the demo. Code and plan are in English.
- **Production**: the API serves the built React files, so there is one site and no CORS. In dev, Vite proxies `/api` to the API.

## Open questions

1. **The demo app in the video** (`localhost:5077`, "Profesi Jemaat Demo"): do you have its source code? If you do, we could extend it instead of starting fresh. Then this plan changes.
2. **Members who drop off a new master list**: should their profile be hidden automatically? Plan: no. Their master row becomes inactive, so they can't sign up again, but an existing profile stays until the admin removes it.
3. **Categories ("Bidang usaha")**: Plan: Konstruksi, Kuliner, Jasa Keuangan, Teknologi, Perdagangan, Pendidikan, Kesehatan, Hukum, Lainnya. Should any be added or removed?
4. **Hosting** (where it runs) is not part of this plan. Is that OK?

## Existing code to reuse/extend

- **This repo**: empty (just made). There is nothing to reuse.
- **Demo app from the video**: its code is not here. See open question 1.
- **Framework parts we use, so we don't write our own**:
  - ASP.NET Core cookie auth for admin login (no hand-made tokens).
  - `PasswordHasher<T>` from ASP.NET Core Identity for the admin password (no hand-made hashing).
  - EF Core + migrations for the database.
  - ClosedXML to read the xlsx (no hand-made xlsx reader).
  - The built-in `ProblemDetails` for errors.
- **Shared inside this plan**:
  - `TestWorkbook` (in `tests/ProfesiJemaat.TestSupport`) builds fake xlsx files. Both the unit tests (step 5) and the integration tests (step 7) use it. Nothing is copy-pasted.
  - `AppFactory` (integration tests) is made once in step 6. Steps 7–10 reuse it.

## Layout

```
ProfesiJemaat.slnx
src/ProfesiJemaat.Api/                 ASP.NET Core Web API (.NET 10), EF Core SQLite
  Phones/  Names/  MasterList/  Data/  Registration/  Profiles/  Admin/
tests/ProfesiJemaat.Api.Tests/         unit tests (xUnit), same folders as the API
tests/ProfesiJemaat.Api.IntegrationTests/  WebApplicationFactory + SQLite in-memory
tests/ProfesiJemaat.TestSupport/       TestWorkbook (fake xlsx builder)
web/                                   React + Vite + TypeScript, Vitest + Testing Library
```

## Flow (target)

### Sign-up

- Entry: `RegisterPage` → "Kirim" → `POST /api/registrations`.
- Check the input: name, phone and consent are required, and the category must be in the list → else `400`.
- `PhoneNumberNormalizer.TryNormalize(phone)` → else `400 invalid_phone`.
- Find an **active** `MasterMember` with the same `PhoneNormalized` → else `422 no_master_match`.
- `NameMatcher.Matches(typedName, master.FullName)` → else `422 no_master_match`.
- Does an active `Profile` already exist for this master member? → `409 already_registered`.
- Save a `Profile` with `Status = Active` → `201 { id }`.
- End: `GET /api/profiles` now shows the new card.

```mermaid
flowchart TD
  A["RegisterPage: Kirim"] --> B["POST /api/registrations"]
  B --> C{input valid?}
  C -- no --> E1["400 ValidationProblem, nothing saved"]
  C -- yes --> D["PhoneNumberNormalizer.TryNormalize"]
  D -- false --> E2["400 invalid_phone, nothing saved"]
  D -- true --> F{active MasterMember with this phone?}
  F -- no --> E3["422 no_master_match, nothing saved"]
  F -- yes --> G["NameMatcher.Matches"]
  G -- false --> E3
  G -- true --> H{active Profile exists?}
  H -- yes --> E4["409 already_registered, nothing saved"]
  H -- no --> I["save Profile, Status Active"]
  I --> J["201 Created"]
  J --> K["GET /api/profiles shows the card"]
```

### Master list upload

- Entry: `AdminPage` → "Upload" → `POST /api/admin/master-list` (multipart, field `file`).
- No admin cookie → `401`.
- `MasterListParser.Parse(stream)` → not an xlsx, or no `No.Contact` header → `400 invalid_master_list`.
- `MasterListImporter.ImportAsync(result, fileName)`:
  - Matches rows by `PhoneNormalized`. New phone → add. Known phone → update.
  - Active members missing from the file → `IsActive = false`.
  - Bad rows are skipped and listed.
- End: `200 { added, updated, deactivated, errors: [{ row, reason }] }`.

```mermaid
flowchart TD
  A["AdminPage: Upload"] --> B["POST /api/admin/master-list"]
  B --> C{admin cookie?}
  C -- no --> E1["401, nothing changed"]
  C -- yes --> D["MasterListParser.Parse"]
  D -- "bad file / no header" --> E2["400 invalid_master_list, nothing changed"]
  D -- "rows + row errors" --> F["MasterListImporter.ImportAsync"]
  F --> G["add / update by phone, deactivate missing"]
  G --> H["200 added, updated, deactivated, errors"]
```

## Test contract

Namespaces = `ProfesiJemaat.Api` + folder (file-scoped). Tests mirror them, e.g. `ProfesiJemaat.Api.Tests.Phones`.

### `Phones/PhoneNumberNormalizer`

- `public static bool TryNormalize(string? input, out string normalized)`
- Rule:
  - Keep digits only (drop `+`, spaces, `-`, `.`, `(`, `)`).
  - Starts with `0` → `62` + the rest. Starts with `62` → keep it. Starts with `8` → `62` + all of it. Anything else → false.
  - The result must be 11–15 digits long.

| Input | Result |
|---|---|
| `081211112222` | true, `6281211112222` |
| `+62 812-1111-2222` | true, `6281211112222` |
| `6281211112222` | true, `6281211112222` |
| `8119990001` (how Excel stores it, without the 0) | true, `628119990001` |
| `819000111` | true, `62819000111` |
| `null`, `""`, `abc`, `0812`, `0812345678901234`, `1234567890` | false |

### `Names/NameMatcher`

- `public static bool Matches(string? typedName, string masterName)`
- Rule:
  - Lowercase everything, and keep only letters inside each word.
  - Join the master name into one string (`RobertoLumi` → `robertolumi`).
  - The first typed word must be 3+ letters, and the master string must **start with** it.
  - **Every** typed word must appear somewhere in the master string.

| Typed | Master | Result |
|---|---|---|
| `Yakob Pattiraja` | `Yakob Pattiraja` | true |
| `yakob pattiraja` | `Yakob Pattiraja` | true |
| `Roberto Lumi` | `RobertoLumi` | true |
| `Hendra Nainggolan` | `Hendra T. Nainggolan` | true |
| `Yakob` | `Yakob Pattiraja` | true |
| `Pattiraja` | `Yakob Pattiraja` | false (doesn't start with the first name) |
| `Yakob Lumi` | `Yakob Pattiraja` | false |
| `Budi Hartono` | `Yakob Pattiraja` | false |
| `Ya` | `Yakob Pattiraja` | false (too short) |
| `null` / `""` | any | false |

### `MasterList/MasterListParser`

- `public static MasterListParseResult Parse(Stream xlsx)`
- `public sealed record MasterListParseResult(IReadOnlyList<MasterListRow> Rows, IReadOnlyList<MasterListRowError> Errors)`
- `public sealed record MasterListRow(int RowNumber, string FullName, string PhoneNormalized, string? Sekpel, string? Age, string? Hobby, string? Address, string? Job, bool? HasBusiness, string? BusinessName, string? BusinessField, string? Skills)`
- `public sealed record MasterListRowError(int RowNumber, string Reason)`. Reasons: `missing_name`, `invalid_phone`, `duplicate_phone`.
- `public sealed class MasterListFormatException : Exception`: not an xlsx, or no `No.Contact` header in the first 5 rows of the first sheet.
- Rules:
  - The header row is the first row with a `No.Contact` cell. Title rows above it are skipped.
  - Headers are matched by text: lowercase, spaces collapsed, and the `:` at the end dropped. So `Badan Usaha  bergerak di bidang:` (with two spaces) still matches.
  - `Ya` → `true`, `Tidak` → `false`, empty → `null`.
  - `BusinessName` / `BusinessField` values `-`, `N/A`, `0`, `Tidak`, `Tidak ada` and empty → `null`.
  - A row with an empty phone and empty name is skipped silently, since it is an empty row.

### Data (`Data/`)

- `MasterMember`: `Id`, `PhoneNormalized` (unique), `FullName`, `Sekpel?`, `Age?`, `Hobby?`, `Address?`, `Job?`, `HasBusiness?`, `BusinessName?`, `BusinessField?`, `Skills?`, `IsActive`, `UpdatedAt`.
- `Profile`: `Id`, `MasterMemberId`, `Name`, `PhoneNormalized`, `Email?`, `Company?`, `BusinessField`, `JobTitle?`, `Address?`, `Certification?`, `Hobby?`, `ConsentAt`, `Status` (`Active` / `Removed`), `CreatedAt`, `Links`.
- `ProfileLink`: `Id`, `ProfileId`, `Label`, `Url`.
- `AdminUser`: `Id`, `Email` (unique), `PasswordHash`.
- `MasterListImport`: `Id`, `FileName`, `ImportedAt`, `Added`, `Updated`, `Deactivated`, `ErrorCount`.
- `Categories.All`: fixed list (see open question 3).

### Endpoints

| Route | Auth | Success | Errors |
|---|---|---|---|
| `GET /api/health` | – | `200 "ok"` | – |
| `POST /api/admin/login` `{ email, password }` | – | `204` + cookie | `401` |
| `POST /api/admin/logout` | admin | `204` | `401` |
| `GET /api/admin/me` | admin | `200 { email }` | `401` |
| `POST /api/admin/master-list` (multipart `file`) | admin | `200 { added, updated, deactivated, errors: [{ row, reason }] }` | `400 invalid_master_list`, `401` |
| `GET /api/admin/profiles` | admin | `200 [AdminProfile]` (all, with `status`) | `401` |
| `DELETE /api/admin/profiles/{id}` | admin | `204`, `Status = Removed` | `404`, `401` |
| `POST /api/registrations` `RegistrationRequest` | – | `201 { id }` | `400` validation, `400 invalid_phone`, `422 no_master_match`, `409 already_registered` |
| `GET /api/profiles?q=&category=` | – | `200 [ProfileCard]`, active only, sorted by name | – |
| `GET /api/categories` | – | `200 ["Konstruksi", ...]` | – |

- Error bodies are `ProblemDetails` with an extra `code` field (e.g. `"code": "no_master_match"`).
- `RegistrationRequest`: `name`, `phone`, `email?`, `company?`, `businessField`, `jobTitle?`, `address?`, `certification?`, `hobby?`, `links: [{ label, url }]`, `consent`.
- `ProfileCard`: `id`, `name`, `company`, `businessField`, `jobTitle`, `address`, `phone` (shown as `+62...`), `email`, `hobby`, `certification`, `links`.
- `q` searches name, category, company, job title, address, hobby and certification. It ignores upper/lower case.

### React (`web/src/`)

- `api.ts`: `searchProfiles(q, category)`, `getCategories()`, `register(request)`, `adminLogin(email, password)`, `adminMe()`, `uploadMasterList(file)`, `getAdminProfiles()`, `removeProfile(id)`.
- Pages: `pages/DirectoryPage.tsx` (`/`), `pages/RegisterPage.tsx` (`/daftar`), `pages/AdminPage.tsx` (`/admin`).
- Error texts on `RegisterPage`:
  - `no_master_match` → "Nomor telepon dan nama tidak cocok dengan data jemaat. Hubungi sekretariat gereja."
  - `already_registered` → "Nomor ini sudah terdaftar."
  - `invalid_phone` → "Nomor telepon tidak valid."
  - `201` → "Pendaftaran berhasil." plus a link to `/`.

## Coding rules

- No comments unless they explain a non-obvious "why". A comment ends with a period.
- `Count == 0` / `Count > 0`, not `Any()`.
- Namespace = root namespace + folder, file-scoped. Tests mirror the namespace of the code they test.
- Remove unused `using`s in every touched file, then build to confirm.
- A method that uses async code ends in `Async`.
- Reuse before copy-paste (e.g. one `TestWorkbook`, one `AppFactory`).
- Commits: `PJ-1: step <n> — <title>`. No Claude author or co-author lines.
- No real member data in git. Tests use fake names and numbers.

## Steps

### Step 1 — Set up the solution and the React app

- **Change**:
  - `ProfesiJemaat.slnx`, plus `src/ProfesiJemaat.Api` (`dotnet new webapi --use-controllers`).
  - `tests/ProfesiJemaat.Api.Tests` (xUnit), `tests/ProfesiJemaat.Api.IntegrationTests` (xUnit + `Microsoft.AspNetCore.Mvc.Testing`), `tests/ProfesiJemaat.TestSupport` (class library + ClosedXML).
  - `web/`: Vite `react-ts` template, `react-router-dom`, `vitest`, `@testing-library/react`, `@testing-library/jest-dom`, `jsdom`. `"test": "vitest"`.
  - API on port `5077`. Vite proxies `/api` → `http://localhost:5077`.
  - `GET /api/health` → `"ok"`.
  - `.gitignore`: .NET + Node defaults, plus `*.xlsx`, `*.db`, `*.db-shm`, `*.db-wal`.
  - `Directory.Build.props`: `Nullable` and `ImplicitUsings` on.
- **Tests**: none. This step is setup only.
- **Manual test**:
  - `dotnet build` → no errors.
  - `dotnet run --project src/ProfesiJemaat.Api`, then `curl http://localhost:5077/api/health` → `ok`.
  - `npm --prefix web run dev` → http://localhost:5173 shows the Vite start page.
  - `dotnet test` and `npm --prefix web test -- --run` → run, 0 tests.

### Step 2 — Database schema

- **Change**:
  - Entities from "Data" above, plus `AppDbContext` (SQLite, connection string `Data Source=app.db`).
  - Unique index on `MasterMember.PhoneNormalized` and on `AdminUser.Email`.
  - Migration `InitialCreate`. `Database.MigrateAsync()` runs on start.
- **Tests**: none. This step is schema only. The integration tests in steps 6–10 use it.
- **Manual test**:
  - `dotnet run --project src/ProfesiJemaat.Api` → `src/ProfesiJemaat.Api/app.db` appears.
  - `sqlite3 src/ProfesiJemaat.Api/app.db ".tables"` → lists `MasterMembers`, `Profiles`, `ProfileLinks`, `AdminUsers`, `MasterListImports`.

### Step 3 — tests: phone number normalizing

- **Tests**: `tests/ProfesiJemaat.Api.Tests/Phones/PhoneNumberNormalizerTests.cs`
  - `TryNormalize_LocalFormat_Returns62Format`: `081211112222` → `6281211112222`.
  - `TryNormalize_WithPlusSpacesAndDashes_Returns62Format`: `+62 812-1111-2222`.
  - `TryNormalize_Already62_ReturnsSame`.
  - `TryNormalize_MissingLeadingZero_Adds62`: `8119990001` → `628119990001`.
  - `TryNormalize_ShortestValid_ReturnsTrue`: `819000111` → `62819000111`.
  - `TryNormalize_InvalidInput_ReturnsFalse` (Theory): `null`, `""`, `abc`, `0812`, `0812345678901234`, `1234567890`.
- **Stubs**: `PhoneNumberNormalizer.TryNormalize` → throws `NotImplementedException`.
- **Command**: `dotnet test tests/ProfesiJemaat.Api.Tests --filter "FullyQualifiedName~PhoneNumberNormalizerTests"`
- **Expected red**: all fail with `NotImplementedException`.

### Step 4 — tests: name matching

- **Tests**: `tests/ProfesiJemaat.Api.Tests/Names/NameMatcherTests.cs`
  - `Matches_SameNameAnyCaseOrSpacing_ReturnsTrue` (Theory): the first 3 rows of the name table.
  - `Matches_MiddleInitialLeftOut_ReturnsTrue`: `Hendra Nainggolan` vs `Hendra T. Nainggolan`.
  - `Matches_FirstNameOnly_ReturnsTrue`: `Yakob`.
  - `Matches_WrongOrMissingFirstName_ReturnsFalse` (Theory): `Pattiraja`, `Yakob Lumi`, `Budi Hartono`.
  - `Matches_TooShortOrEmpty_ReturnsFalse` (Theory): `Ya`, `""`, `null`.
- **Stubs**: `NameMatcher.Matches` → throws `NotImplementedException`.
- **Command**: `dotnet test tests/ProfesiJemaat.Api.Tests --filter "FullyQualifiedName~NameMatcherTests"`
- **Expected red**: all fail with `NotImplementedException`.

### Step 5 — tests: reading the master xlsx

- **Tests**: `tests/ProfesiJemaat.Api.Tests/MasterList/MasterListParserTests.cs`
  - `Parse_HeaderBelowTitleRow_ReadsAllRows`: title row + header + 2 people → 2 rows, no errors.
  - `Parse_PhoneStoredAsNumber_NormalizesPhone`: numeric cell `8119990001` → `628119990001`.
  - `Parse_YaTidakEmpty_MapsHasBusiness`: `true` / `false` / `null`.
  - `Parse_PlaceholderBusinessName_ReturnsNull` (Theory): `-`, `N/A`, `0`, `Tidak`, `Tidak ada`.
  - `Parse_InvalidPhone_AddsRowErrorAndKeepsOtherRows`: error `(row, invalid_phone)`. The other rows are still read.
  - `Parse_DuplicatePhone_AddsErrorForSecondRow`: `duplicate_phone`.
  - `Parse_MissingName_AddsRowError`: `missing_name`.
  - `Parse_EmptyRow_IsSkippedWithoutError`.
  - `Parse_NoPhoneHeader_ThrowsMasterListFormatException`.
  - `Parse_NotAnXlsx_ThrowsMasterListFormatException`.
- **Helper (real code, not a stub)**: `tests/ProfesiJemaat.TestSupport/TestWorkbook.cs` → `TestWorkbook.Build(params object?[][] personRows)` returns a `MemoryStream` with the real title row + header row + the rows. Fake data only.
- **Stubs**: `MasterListParser.Parse` → throws. Records `MasterListParseResult`, `MasterListRow`, `MasterListRowError`, and an empty class `MasterListFormatException`.
- **Command**: `dotnet test tests/ProfesiJemaat.Api.Tests --filter "FullyQualifiedName~MasterListParserTests"`
- **Expected red**: all fail with `NotImplementedException`. The two "throws" tests fail because the exception type is wrong.

### Step 6 — tests: admin login (integration)

- **Tests**: `tests/ProfesiJemaat.Api.IntegrationTests/Admin/AdminAuthEndpointTests.cs`
  - `Login_RightPassword_Returns204AndSetsCookie`.
  - `Login_WrongPassword_Returns401`.
  - `Me_WithoutLogin_Returns401`.
  - `Me_AfterLogin_Returns200WithEmail`.
- **Helper (real code)**: `tests/ProfesiJemaat.Api.IntegrationTests/Infrastructure/AppFactory.cs`
  - `WebApplicationFactory<Program>` with SQLite in-memory (one open connection per factory).
  - Test admin config `Admin:Email` = `admin@test.local`, with a test password set in the factory.
  - Helpers `LoginAsAdminAsync(HttpClient)` and `SeedAsync(Func<AppDbContext, Task>)`.
- **Stubs**: `AdminAuthController` with `LoginAsync`, `LogoutAsync`, `Me` → throw. No `[Authorize]` yet.
- **Command**: `dotnet test tests/ProfesiJemaat.Api.IntegrationTests --filter "FullyQualifiedName~AdminAuthEndpointTests"`
- **Expected red**: the status code checks fail (`500` from the stubs instead of `204`/`401`/`200`).

### Step 7 — tests: master list upload (integration)

- **Tests**: `tests/ProfesiJemaat.Api.IntegrationTests/Admin/MasterListEndpointTests.cs` (uses `TestWorkbook`)
  - `Upload_NewFile_AddsAllRows`: 2 people → `added 2, updated 0, deactivated 0`.
  - `Upload_SecondFile_AddsUpdatesAndDeactivates`: file A (P1, P2), then file B (P2 with a new address, P3) → `added 1, updated 1, deactivated 1`. P1 `IsActive = false`, and P2 has the new address.
  - `Upload_FileWithBadRow_ImportsGoodRowsAndListsError`: `errors: [{ row, "invalid_phone" }]`.
  - `Upload_NotAnXlsx_Returns400InvalidMasterList`.
  - `Upload_WithoutLogin_Returns401`.
- **Stubs**: `MasterListController.UploadAsync` → throws. `MasterListImporter.ImportAsync` → throws. Record `MasterListImportResult`.
- **Command**: `dotnet test tests/ProfesiJemaat.Api.IntegrationTests --filter "FullyQualifiedName~MasterListEndpointTests"`
- **Expected red**: the status code checks fail (`500`).

### Step 8 — tests: sign-up (integration)

- **Tests**: `tests/ProfesiJemaat.Api.IntegrationTests/Registration/RegistrationsEndpointTests.cs`
  - Seed: an active master member `Yakob Pattiraja`, `6281211112222` (fake data).
  - `Register_PhoneAndNameMatch_Returns201AndSavesActiveProfile`.
  - `Register_PhoneInOtherFormat_StillMatches`: `+62 812-1111-2222`.
  - `Register_PhoneNotInMasterList_Returns422NoMasterMatch`: nothing saved.
  - `Register_NameDoesNotMatch_Returns422NoMasterMatch`: same `code`, nothing saved.
  - `Register_MasterMemberInactive_Returns422NoMasterMatch`.
  - `Register_InvalidPhone_Returns400InvalidPhone`.
  - `Register_NoConsent_Returns400`.
  - `Register_UnknownCategory_Returns400`.
  - `Register_SameMemberTwice_Returns409AlreadyRegistered`.
  - `Register_AfterProfileRemoved_Returns201`.
- **Stubs**: `RegistrationsController.RegisterAsync` → throws. Records `RegistrationRequest` and `RegistrationLinkRequest`.
- **Command**: `dotnet test tests/ProfesiJemaat.Api.IntegrationTests --filter "FullyQualifiedName~RegistrationsEndpointTests"`
- **Expected red**: the status code checks fail (`500`).

### Step 9 — tests: directory search (integration)

- **Tests**: `tests/ProfesiJemaat.Api.IntegrationTests/Profiles/ProfilesEndpointTests.cs`
  - `Search_NoFilter_ReturnsActiveProfilesSortedByName`.
  - `Search_Query_MatchesAnySearchFieldIgnoringCase` (Theory): name, job title, hobby, address.
  - `Search_Category_ReturnsOnlyThatCategory`.
  - `Search_RemovedProfile_IsNotReturned`.
  - `Search_Phone_IsShownWithPlus`: `+6281211112222`.
  - `Categories_ReturnsFixedList`.
- **Stubs**: `ProfilesController.SearchAsync` and `CategoriesController.Get` → throw. Record `ProfileCard`.
- **Command**: `dotnet test tests/ProfesiJemaat.Api.IntegrationTests --filter "FullyQualifiedName~ProfilesEndpointTests"`
- **Expected red**: the status code checks fail (`500`).

### Step 10 — tests: admin list and remove profiles (integration)

- **Tests**: `tests/ProfesiJemaat.Api.IntegrationTests/Admin/AdminProfilesEndpointTests.cs`
  - `GetAll_AfterLogin_ReturnsAllProfilesWithStatus`: active + removed.
  - `Remove_ExistingProfile_Returns204AndSetsRemoved`.
  - `Remove_UnknownId_Returns404`.
  - `Remove_WithoutLogin_Returns401`.
- **Stubs**: `AdminProfilesController.GetAllAsync` and `RemoveAsync` → throw. Record `AdminProfile`.
- **Command**: `dotnet test tests/ProfesiJemaat.Api.IntegrationTests --filter "FullyQualifiedName~AdminProfilesEndpointTests"`
- **Expected red**: the status code checks fail (`500`).

### Step 11 — tests: directory page (React)

- **Tests**: `web/src/pages/DirectoryPage.test.tsx` (fake `fetch` with `vi.stubGlobal`)
  - shows one card per profile from `/api/profiles`.
  - typing `guru` in the search box calls `/api/profiles?q=guru`.
  - choosing a category calls `/api/profiles?category=Pendidikan`.
  - empty list → shows "Belum ada profil."
- **Stubs**: `DirectoryPage` throws `new Error('Not implemented')`. `api.ts` functions throw.
- **Command**: `npm --prefix web test -- --run src/pages/DirectoryPage.test.tsx`
- **Expected red**: all fail with "Not implemented".

### Step 12 — tests: sign-up page (React)

- **Tests**: `web/src/pages/RegisterPage.test.tsx`
  - the "Kirim" button is disabled until consent is ticked.
  - `201` → shows "Pendaftaran berhasil." and a link to `/`.
  - `422 no_master_match`, `409 already_registered` and `400 invalid_phone` → show the texts from the test contract (Theory-style `it.each`).
- **Stubs**: `RegisterPage` throws.
- **Command**: `npm --prefix web test -- --run src/pages/RegisterPage.test.tsx`
- **Expected red**: all fail with "Not implemented".

### Step 13 — tests: admin page (React)

- **Tests**: `web/src/pages/AdminPage.test.tsx`
  - `/api/admin/me` returns `401` → shows the login form.
  - after an upload → shows "2 ditambah, 1 diubah, 1 dinonaktifkan" and "Baris 5: nomor telepon tidak valid".
  - "Hapus" on a profile, after confirm → calls `DELETE /api/admin/profiles/7`.
- **Stubs**: `AdminPage` throws.
- **Command**: `npm --prefix web test -- --run src/pages/AdminPage.test.tsx`
- **Expected red**: all fail with "Not implemented".

### Step 14 — phone number normalizing

- **Change**: build `PhoneNumberNormalizer.TryNormalize` with the rule in the test contract.
- **Turns green**: all `PhoneNumberNormalizerTests` (step 3).
- **Manual test**:
  - Run the step 3 command → all green.
  - Read the test names in the output. Each table row from the contract is there.

### Step 15 — name matching

- **Change**: build `NameMatcher.Matches` with the rule in the test contract.
- **Turns green**: all `NameMatcherTests` (step 4).
- **Manual test**:
  - Run the step 4 command → all green.

### Step 16 — read the master xlsx

- **Change**: build `MasterListParser.Parse` with ClosedXML. Find columns by header text. Uses `PhoneNumberNormalizer`.
- **Turns green**: all `MasterListParserTests` (step 5).
- **Manual test**:
  - Run the step 5 command → all green.
  - Optional: in a scratch test that you don't commit, parse the real Sept 2026 file → 32 rows, 0 errors.

### Step 17 — admin login

- **Change**:
  - Cookie auth. API calls get `401` instead of a redirect to a login page.
  - At start, if there is no admin yet, create one from config `Admin:Email` + `Admin:Password` (dev: `dotnet user-secrets`). Hash it with `PasswordHasher<AdminUser>`.
  - Build `LoginAsync`, `LogoutAsync` and `Me`. `[Authorize]` on admin routes.
- **Turns green**: all `AdminAuthEndpointTests` (step 6).
- **Manual test**:
  - `dotnet user-secrets --project src/ProfesiJemaat.Api set "Admin:Email" "admin@local.test"`, and the same for `Admin:Password` with a password you choose.
  - Run the API.
  - `curl -i -c /tmp/pj.txt -H "Content-Type: application/json" -d '{"email":"admin@local.test","password":"<yours>"}' http://localhost:5077/api/admin/login` → `204` with `Set-Cookie`.
  - `curl -i -b /tmp/pj.txt http://localhost:5077/api/admin/me` → `200 {"email":"admin@local.test"}`. Without `-b` → `401`.

### Step 18 — master list upload endpoint

- **Change**: build `MasterListImporter.ImportAsync` (add / update / deactivate, plus a `MasterListImport` row) and `MasterListController.UploadAsync`.
- **Turns green**: all `MasterListEndpointTests` (step 7).
- **Manual test**:
  - Log in like in step 17.
  - `curl -b /tmp/pj.txt -F "file=@/Users/aldo.sebastian/Downloads/GPIB Workship Database Sept 2026.xlsx" http://localhost:5077/api/admin/master-list` → `added 32, updated 0, deactivated 0, errors []`.
  - Run the same command again → `added 0, updated 32, deactivated 0`.

### Step 19 — sign-up endpoint

- **Change**: build `RegistrationsController.RegisterAsync` with the flow from "Flow (target)".
- **Turns green**: all `RegistrationsEndpointTests` (step 8).
- **Manual test** (after the step 18 upload, with a real row from your file):
  - `POST /api/registrations` with that row's name + phone (typed as `08...`), a category and `consent: true` → `201`.
  - The same again → `409 already_registered`.
  - The same phone with a different name → `422 no_master_match`.

### Step 20 — directory search endpoint

- **Change**: build `ProfilesController.SearchAsync` and `CategoriesController.Get`.
- **Turns green**: all `ProfilesEndpointTests` (step 9).
- **Manual test**:
  - `curl "http://localhost:5077/api/profiles"` → shows the profile from step 19.
  - `curl "http://localhost:5077/api/profiles?q=<part of their job>"` → the same profile. `?q=zzz` → `[]`.

### Step 21 — admin list and remove profiles

- **Change**: build `AdminProfilesController.GetAllAsync` and `RemoveAsync` (sets `Status = Removed`).
- **Turns green**: all `AdminProfilesEndpointTests` (step 10).
- **Manual test**:
  - `curl -b /tmp/pj.txt http://localhost:5077/api/admin/profiles` → lists the step 19 profile.
  - `curl -i -X DELETE -b /tmp/pj.txt http://localhost:5077/api/admin/profiles/<id>` → `204`.
  - `GET /api/profiles` → the profile is gone.

### Step 22 — directory page

- **Change**: build `api.ts` (search + categories), `DirectoryPage` (search box, category select, cards with initials) and the app layout with routes `/`, `/daftar`, `/admin`.
- **Turns green**: all `DirectoryPage.test.tsx` (step 11).
- **Manual test**:
  - Run the API + `npm --prefix web run dev`, then open http://localhost:5173.
  - The cards show. Typing part of a name filters them, and the category select filters them.

### Step 23 — sign-up page

- **Change**: build `RegisterPage` with the fields from `RegistrationRequest`, "Tambah link", the consent box and the error texts.
- **Turns green**: all `RegisterPage.test.tsx` (step 12).
- **Manual test**:
  - Open http://localhost:5173/daftar and sign up with a real row (after removing the step 19 profile) → "Pendaftaran berhasil.", and the card is on `/`.
  - The same phone with a wrong name → the `no_master_match` text.

### Step 24 — admin page

- **Change**: build `AdminPage` (login form, xlsx upload with a result summary, profile list with "Hapus", logout).
- **Turns green**: all `AdminPage.test.tsx` (step 13).
- **Manual test**:
  - Open http://localhost:5173/admin → the login form shows. Log in.
  - Upload the Sept 2026 xlsx → "0 ditambah, 32 diubah, 0 dinonaktifkan".
  - Click "Hapus" on a profile → it disappears from `/`.

### Step 25 — README

- **Change**: `README.md`: what the app does, how to run it (API + web), how to set the admin with user-secrets, how to run the tests, how to upload the master list, and the rule "never commit the xlsx or app.db".
- **Tests**: none. This step is docs only.
- **Manual test**: follow the README on a clean clone of the branch → the app runs and the tests run.

## Documentation impact

- There are no docs yet. Step 25 writes `README.md`.

## Later (not in v1)

- Member login + "edit my profile" (with the phone + name check again).
- A rate limit on `POST /api/registrations` (e.g. 5 per minute per IP).
- Photo upload.
- Hosting + backups of `app.db`.

## Log

### Steps 1–25: built in one go — 2026-11-06
- Commits: backend, frontend, README (see `git log`).
- How: the user asked for all steps at once. Two sonnet subagents built it in parallel (backend: steps 1–10 and 14–21; frontend: steps 1 and 11–13, 22–24). No separate red runs or review stops.
- Tests: 38 unit, 39 integration, 12 React. All green.
- Added after review (main model):
  - A master list with no valid rows → `400 invalid_master_list`, nothing changed. Before this, a wrong sheet would deactivate every member. Test: `Upload_NoValidRows_Returns400AndKeepsMembersActive`.
  - The SPA fallback served `index.html` for `/assets/*.js`, so the page was blank. Now `api/**` → 404, and `{*path:nonfile}` → `index.html`. Tests: `SpaFallbackTests`.
  - Search `q` also matches the category (e.g. `hukum`).
- Changes from the contract:
  - `adminLogout()` was added to `api.ts`.
  - `AdminProfile` = `{ id, name, phone, email, company, businessField, jobTitle, status, createdAt }`.
  - `MasterListController` sits in `Admin/`.
- Manual test (real Sept 2026 xlsx, local only):
  - Upload → `added 32, errors []`. Upload again → `updated 32`.
  - A real member's name + phone typed as `08..-....-....` → 201. The same again → 409. The right phone with a wrong name → 422. An unknown phone → 422.
  - A name stored without a space in the list matched when typed with a space → 201.
  - Sign-up in the browser with a real member → "Pendaftaran berhasil.", and the card is on `/`.
  - No real names or numbers are kept in this repo. Plan and tests use made-up data only.
  - `app.db` was deleted afterwards.
- Result: built and checked by the main model. The user has not tested it yet.

