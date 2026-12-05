# Development Guide

Prerequisites: Visual Studio 2026, .NET 10 SDK, SQL Server Express LocalDB, matching EF Core CLI tools. Commands below use observed project directory names at repository root; adjust only if physical paths differ.

```powershell
dotnet restore
dotnet build
dotnet test
dotnet ef migrations list --project JobHunter.Infrastructure --startup-project JobHunter.API --context JobHunterDbContext
```
When schema changes, back up data and create a named migration, review Up/Down and backfill requirements, then apply:
```powershell
dotnet ef migrations add MigrationName --project JobHunter.Infrastructure --startup-project JobHunter.API --context JobHunterDbContext --output-dir Persistence/Migrations
dotnet ef database update --project JobHunter.Infrastructure --startup-project JobHunter.API --context JobHunterDbContext
```
Do not re-create InitialCreate on an existing database. Keep EF packages/CLI aligned. Configure Jooble:ApiKey in API User Secrets, never in committed settings. Keep actual CVs and personal data out of repository. Run both projects in separate terminals:
```powershell
dotnet run --project JobHunter.API --launch-profile https
dotnet run --project JobHunter.Presentation --launch-profile https
```
Observed API HTTPS port 7129, UI 7184; verify launch settings and Presentation ApiSettings:BaseUrl. Check /api/jobs, /api/search-profiles, /api/quota/jooble and /api/search-executions. Remove development-only diagnostic routes when no longer needed. Use trusted dev certificate; never disable TLS validation.

## List filtering implementation (planned 1.2.D)
Keep filter/sort state and pure query logic in Presentation. Use typed criteria, case-insensitive text matching, explicit nullable values, local date boundaries and stable sorting. Do not add EF migrations or API query parameters for the initial in-memory implementation. Preserve criteria during refresh, recalculate counts after mutations and test reset. Add pure helper tests before UI wiring; keep existing files and namespaces unless a targeted change is necessary.

For lifecycle smoke testing also check /api/applications and the Applications UI. A successful unit/integration run alone does not validate API DI. Keep IJobApplicationRepository registration in Infrastructure composition and remove any temporary duplicate registration after verifying startup.

## Workflow
Implement vertical slices (domain through UI), preserve existing folders and interfaces unless change is required, review migration impact, run targeted and full regression tests, then commit. No automatic scheduler or new source activation until configured and tested. Keep planned features marked planned. Before public deployment implement authentication, authorization, privacy controls, secure storage and deployment hardening.
