# v1.3.0 – Professional Profile

## Scope

One local editable professional profile, designed as the input to the future v1.4 CV generator. Includes personal/contact details, skills with categories and proficiency, work experience, education, portfolio projects, languages (CEFR A1–C2 or native), and certifications. Dates and contact fields may remain unknown. Skill evidence can be a concrete example, a supporting HTTP(S) URL, or a link to a project/work-experience entry. The owner explicitly confirms evidence; this is not third-party credential verification. No external service or AI receives profile data. The application does not invent profile facts.

## Architecture

```mermaid
flowchart TD
  UI[Blazor ProfessionalProfile] --> Client[ProfessionalProfileApiClient]
  Client --> API[ProfessionalProfileController]
  API --> App[IProfessionalProfileService]
  App --> Domain[ProfessionalProfile aggregate]
  App --> Repo[IProfessionalProfileRepository]
  Repo --> EF[EF Core JobHunterDbContext]
  EF --> DB[(SQL Server LocalDB)]
```

```mermaid
erDiagram
  ProfessionalProfiles ||--o{ ProfileEntries : owns
  ProfessionalProfiles {
    int Id PK
    guid Version
    string FullName
    string Email
    string Phone
    string Location
    string Headline
    string Summary
    string PortfolioUrl
    string LinkedInUrl
    datetime UpdatedAt
  }
  ProfileEntries {
    guid Id PK
    int ProfessionalProfileId FK
    int Kind
    string Title
    string Category
    string Organization
    string Level
    string Description
    string Evidence
    string Url
    date StartDate
    date EndDate
    guid EvidenceEntryId
    bool IsVerified
    int SortOrder
  }
```

## Design decisions

- One singleton profile; database check constrains Id to 1. No user/account migration in v1.3.
- Six typed entry categories stored in a normalized child table with a discriminator. Shared scalar fields and category-specific validation keep the next CV feature simple. EvidenceEntryId is a validated logical reference, not a second self-referencing FK.
- PUT uses a full draft snapshot: new GUIDs are added, existing GUIDs updated, missing GUIDs deleted; kind cannot change for an existing ID. All checks precede mutation, and one SaveChanges transaction commits the profile and children.
- Version GUID changes on every save, checked both against the client version and by EF concurrency. Stale client writes return 409. SQL Server uniqueness conflicts during simultaneous first creation also return 409. Concurrent child changes roll back when the parent version conflicts.
- Profile editor has expandable per-entry forms, counts, saved-profile JSON export, explicit deletion confirmation, Hungarian/English labels, theme-aware CSS, and preserved navigation settings. Save commits all draft changes; reload discards drafts after confirmation. No auto-save or persistent browser storage of personal data. Language switches or navigation can discard unsaved drafts; the page warns to save first.
- Max 200 entries; field lengths limited server-side. Optional dates are nullable, and start/end order is validated. Links are syntax-validated only and never fetched. Contact information is optional except name.
- No-store responses; profile export includes the saved contact information. Deletion cascades within the active database, not previous backups or downloaded files. The existing app is unauthenticated and local-only; do not expose it on a LAN/public network before access controls are implemented.

## Install / migration

From the solution root, stop the running application, back up `JobHunterDb`, apply the patch ZIP, then:

```powershell
dotnet restore
dotnet build
dotnet ef migrations list --project JobHunter.Infrastructure --startup-project JobHunter.API --context JobHunterDbContext
dotnet ef migrations has-pending-model-changes --project JobHunter.Infrastructure --startup-project JobHunter.API --context JobHunterDbContext
dotnet ef database update --project JobHunter.Infrastructure --startup-project JobHunter.API --context JobHunterDbContext
dotnet test
```

Do not create a second AddProfessionalProfile migration. The package includes `20261205160000_AddProfessionalProfile`, its designer and the updated snapshot. The existing JobPostingSource GUID generation metadata was synchronized with the current configuration; no change to the existing SQL column or data is intended. If pending model changes are reported, stop and inspect before database update. Down migration drops the two new tables and destroys profile data; export/backup before rollback.

## Acceptance checks

1. Start API and Presentation; open `/professional-profile` from the sidebar, in both languages and both themes; toggle sidebar and navigate away/back.
2. Save name and optional contact fields; reload after restart.
3. Create and edit all six kinds, including unknown dates. Remove one entry and save.
4. Add a project, link a skill to it, confirm evidence, save. Remove the project and verify link/confirmation are cleared before save.
5. Verify invalid email/URL, missing name/category/level, inverted dates, and confirmed skill without evidence are rejected without overwriting existing data.
6. Open two browser tabs with the same version; save A, then save B. B must receive a conflict and retain its draft. Reload B and confirm A's data remains.
7. Export saved JSON, confirm Hungarian characters and all saved fields. Do not commit the exported personal profile to Git.
8. Confirm full deletion, verify empty profile after reload, and confirm jobs/applications are unchanged.
9. Confirm existing regression suite passes. New tests cover domain validation, SQLite persistence and conflict handling, API startup DI and isolated HTTP CRUD/export/conflicts. Local SQL Server migration and browser testing are required; a static source review is not a successful build.

## Release

After successful checks, update the roadmap, commit the source and migration, push and tag `v1.3.0`. v1.4 can then consume the profile DTO and domain data without creating fictional evidence or job-specific facts. No CV generation, PDF/DOCX rendering, job matching or automatic skill extraction is introduced in v1.3.
